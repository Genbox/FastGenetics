using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Helpers;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.Reinsertion;

/// <summary>Copies the best parents into the new generation, so that good solutions are not lost.</summary>
public sealed class EliteReinsertion : SurvivorSelection
{
    private readonly bool _fixedSize;
    private readonly double _topPercent;

    /// <summary>Reinserts the top-performing parents into the new generation.</summary>
    /// <param name="topPercent">The fraction of the configured population size to keep, from 0 to 1.</param>
    /// <param name="fixedSize">Whether parents replace children instead of growing the population past its configured size.</param>
    public EliteReinsertion(double topPercent, bool fixedSize = false)
    {
        _topPercent = Guard.Fraction(topPercent);
        _fixedSize = fixedSize;
    }

    /// <inheritdoc />
    public override void Prepare(StaticArray<Entity> population, StaticArray<Entity> newPopulation, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(population);
        ArgumentNullException.ThrowIfNull(newPopulation);

        //We only want N percent. It is relative to the configured size, as the population grows when reinserted entities are added on top of the children.
        int number = Math.Min((int)(context.PopulationSize * _topPercent), population.Count);
        if (_fixedSize)
            newPopulation.TrimTo(context.PopulationSize - number);

        if (number == 0)
            return;

        FitnessOrder.Entry[] indices = context.Order.Best(population, context);

        for (int i = 0; i < number; i++)
            newPopulation.Add(Entity.Copy(newPopulation.NextSlot(0), population[indices[i].Index]));
    }
}