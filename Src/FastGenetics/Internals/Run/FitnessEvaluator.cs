using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Internals.Run;

internal sealed class FitnessEvaluator<T>
{
    private readonly FitnessCache? _cache;
    private readonly long _limit;
    private readonly ParallelOptions _parallel;
    private readonly Simulation<T> _simulation;
    private readonly T[]? _snapshot;

    internal FitnessEvaluator(EvolutionOptions options, ReadOnlySpan<T> data, Simulation<T> simulation, CancellationToken token)
    {
        _simulation = simulation;
        _limit = options.MaxEvaluations;
        int workers = options.MaxDegreeOfParallelism;
        if (workers == 0)
            workers = options.PopulationSize < 256 ? 1 : Environment.ProcessorCount;

        _parallel = new ParallelOptions { CancellationToken = token, MaxDegreeOfParallelism = workers };

        // Parallel workers cannot capture a span.
        if (workers != 1)
            _snapshot = data.ToArray();

        if (options.MaxCacheEntries is {} limit)
            _cache = new FitnessCache(limit, checked(options.PopulationSize * 2));
    }

    internal long CacheHits { get; private set; }
    internal long Evaluations { get; private set; }
    internal int Scored { get; private set; }

    internal void Evaluate(ReadOnlySpan<T> data, StaticArray<Entity> population)
    {
        (Entity[] Work, int Count, int Scored) plan = Prepare(population);
        EvaluateAll(data, plan.Work, plan.Count);
        Finish(population, plan.Count, plan.Scored);
    }

    private (Entity[] Work, int Count, int Scored) Prepare(StaticArray<Entity> population)
    {
        long remaining = _limit - Evaluations;
        if (_cache != null)
            return _cache.Prepare(population, remaining, _parallel.CancellationToken);

        int length = (int)Math.Min(population.Count, remaining);
        return (population.Buffer, length, length);
    }

    private void Finish(StaticArray<Entity> population, int count, int scored)
    {
        Scored = scored;
        _cache?.Finish(population, count, scored);
        CacheHits = checked(CacheHits + (scored - count));
    }

    private void EvaluateAll(ReadOnlySpan<T> data, Entity[] work, int count)
    {
        _parallel.CancellationToken.ThrowIfCancellationRequested();
        if (count == 0)
            return;

        if (_snapshot != null)
        {
            int size = Math.Max(1, count / (4 * Environment.ProcessorCount));
            Parallel.For(0, 1 + ((count - 1) / size), _parallel, chunk => EvaluateRange(_snapshot, work, chunk * size, Math.Min(count, (chunk + 1) * size)));
        }
        else
            EvaluateRange(data, work, 0, count);

        _parallel.CancellationToken.ThrowIfCancellationRequested();
        Evaluations += count;
    }

    private void EvaluateRange(ReadOnlySpan<T> data, Entity[] work, int start, int end)
    {
        for (int i = start; i < end; i++)
        {
            _parallel.CancellationToken.ThrowIfCancellationRequested();
            ref Entity entity = ref work[i];
            entity.Fitness = 0;
            entity.Violation = 0;
            _simulation(data, ref entity);
        }
    }
}