using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.Selection;

/// <summary>
/// Roulette Wheel Selection (also called Fitness-Proportionate Selection) is a probabilistic selection method in genetic algorithms where individuals are selected based on their fitness. Individuals with higher fitness values have a higher probability of being selected, similar to a weighted
/// lottery.
/// </summary>
public sealed class RouletteWheelSelection : ISelection
{
    private readonly SelectionWheel _wheel = new SelectionWheel();

    /// <inheritdoc />
    public void Process(StaticArray<Entity> population, List<int> parents, int maxParents, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(population);
        ArgumentNullException.ThrowIfNull(parents);

        //First we create the roulette wheel. Each entity gets a slice proportional to its fitness.
        SelectionWeights weights = new SelectionWeights(population, context);
        _wheel.Reset(population.Count);
        for (int i = 0; i < population.Count; i++)
            _wheel.Add(weights.Get(population[i]));

        //Then we randomly select from the population
        for (int i = 0; i < maxParents; i++)
            parents.Add(_wheel.Spin(context.Random));
    }
}