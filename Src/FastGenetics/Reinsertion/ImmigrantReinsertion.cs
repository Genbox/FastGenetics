using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Helpers;

namespace Genbox.FastGenetics.Reinsertion;

/// <summary>Replaces some of the children with new random entities, which brings fresh genes into the population.</summary>
/// <param name="fraction">The fraction of the configured population size to replace, from 0 to 1.</param>
/// <param name="inner">The reinsertion to apply afterwards, or null to keep only the children.</param>
/// <exception cref="ArgumentOutOfRangeException"><paramref name="fraction" /> is not between 0 and 1.</exception>
public sealed class ImmigrantReinsertion(double fraction, SurvivorSelection? inner = null) : SurvivorSelection
{
    private readonly double _fraction = Guard.Fraction(fraction);

    /// <inheritdoc />
    public override void Select(StaticArray<Entity> candidates, EvolutionContext context) => inner?.Select(candidates, context);

    /// <inheritdoc />
    public override void Prepare(StaticArray<Entity> population, StaticArray<Entity> newPopulation, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(newPopulation);
        ArgumentNullException.ThrowIfNull(context);
        int count = Math.Min(newPopulation.Count, (int)(_fraction * context.PopulationSize));
        for (int i = 0; i < count; i++)
            newPopulation[i] = context.Create(newPopulation[i]);

        inner?.Prepare(population, newPopulation, context);
    }
}