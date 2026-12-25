using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.Reinsertion;

/// <summary>Keeps the best entities among the parents and children together. The parents are scored again unless <see cref="EvolutionOptions.MaxCacheEntries" /> is set.</summary>
public sealed class FitnessBasedReinsertion : SurvivorSelection
{
    private Entity[] _scratch = [];

    /// <inheritdoc />
    public override void Prepare(StaticArray<Entity> population, StaticArray<Entity> newPopulation, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(population);
        ArgumentNullException.ThrowIfNull(newPopulation);

        for (int i = 0; i < population.Count; i++)
            newPopulation.Add(Entity.Copy(newPopulation.NextSlot(0), population[i]));
    }

    /// <inheritdoc />
    public override void Select(StaticArray<Entity> candidates, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(candidates);

        int count = candidates.Count;
        if (_scratch.Length < count)
            _scratch = new Entity[count];

        FitnessOrder.Entry[] order = context.Order.Best(candidates, context);

        // Reorder every slot to keep discarded gene buffers available for reuse.
        for (int i = 0; i < count; i++)
            _scratch[i] = candidates[order[i].Index];

        Array.Copy(_scratch, candidates.Buffer, count);
        Array.Clear(_scratch, 0, count);
        candidates.TrimTo(context.PopulationSize);
    }
}