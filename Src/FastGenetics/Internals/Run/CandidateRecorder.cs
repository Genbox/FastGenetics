using Genbox.FastGenetics.Engine;
using Microsoft.Extensions.Logging;

namespace Genbox.FastGenetics.Internals.Run;

internal sealed partial class CandidateRecorder(int capacity, EvolutionContext context, Func<Entity, double>? constraint, ILogger logger)
{
    private readonly MinHeap<Entity> _winners = new MinHeap<Entity>(capacity, GenomeComparer.Instance);

    internal Entity? Leader => _winners.Entries.IsEmpty ? null : _winners.Best;
    internal Entity[] Results() => _winners.Entries.ToArray().OrderByDescending(static x => x.Item1).Select(static x => x.Item2).ToArray();

    // Only a new best score resets stagnation.
    internal bool Record(StaticArray<Entity> population, int scored, int generation)
    {
        bool improved = false;

        for (int i = 0; i < scored; i++)
        {
            ref Entity entity = ref population[i];

            if (entity.Generation == 0)
                entity.Generation = generation;

            entity.Violation = constraint?.Invoke(entity) ?? 0;
            if (!(entity.Violation >= 0) || double.IsInfinity(entity.Violation))
                throw new InvalidOperationException("Constraint violation must be finite and nonnegative.");

            if (entity.Violation > 0 || !Keep(entity, generation))
                continue;

            improved = true;
            if (logger.IsEnabled(LogLevel.Debug))
                LogBetterCandidate(logger, entity.Fitness, entity.Tag, string.Join(", ", entity.Genes.AsEnumerable()));
        }

        return improved;
    }

    private bool Keep(Entity entity, int generation)
    {
        double score = context.Orient(entity.Fitness);
        entity.Generation = generation;
        if (!_winners.CanAccept(score))
            return false;

        // A noisy simulation can score the same genome higher on a later visit.
        int i = _winners.Find(entity);

        if (i >= 0)
        {
            (double fitness, Entity saved) = _winners.Entries[i];
            return score > fitness && _winners.Improve(i, score, Entity.Copy(saved, entity));
        }

        return _winners.Add(score, entity, Entity.Copy);
    }

    [LoggerMessage(LogLevel.Debug, "A new best: {Fitness:0.00000} (tag {Tag}). Genes: {Genes}")]
    private static partial void LogBetterCandidate(ILogger logger, double fitness, int tag, string genes);
}