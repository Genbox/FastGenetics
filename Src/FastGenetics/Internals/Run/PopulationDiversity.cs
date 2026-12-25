using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Internals.Run;

internal sealed class PopulationDiversity(EvolutionOptions options, EvolutionContext context)
{
    private const int MaxAttempts = 8;

    private readonly HashSet<Entity> _seen = new HashSet<Entity>(GenomeComparer.Instance);

    internal void Fill(StaticArray<Entity> population)
    {
        while (population.Count < context.PopulationSize)
            population.Add(context.Create(population.NextSlot(0)));
    }

    internal void ReplaceDuplicates(StaticArray<Entity> population)
    {
        if (!options.EliminateDuplicates)
            return;

        _seen.Clear();

        for (int i = 0; i < population.Count; i++)
        {
            ref Entity candidate = ref population[i];

            // Small search spaces may contain fewer genomes than population slots.
            for (int attempt = 0; !_seen.Add(candidate) && attempt < MaxAttempts; attempt++)
            {
                candidate = context.Create(candidate);
                options.Repair?.Invoke(candidate, context);
            }
        }
    }

    internal int? CountDistinct(StaticArray<Entity> population)
    {
        if (!options.TrackDiversity && !options.EliminateDuplicates)
            return null;

        _seen.Clear();
        for (int i = 0; i < population.Count; i++)
            _seen.Add(population[i]);

        return _seen.Count;
    }
}