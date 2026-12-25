using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Helpers;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.Selection;

/// <summary>
/// Stochastic Universal Sampling (SUS) is a selection method that improves upon Roulette Wheel Selection by ensuring a more even distribution of selected individuals. Instead of selecting parents one-by-one probabilistically, SUS selects multiple individuals at fixed intervals along the
/// cumulative probability distribution.
/// </summary>
public sealed class StochasticUniversalSamplingSelection : ISelection
{
    /// <inheritdoc />
    public void Process(StaticArray<Entity> population, List<int> parents, int maxParents, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(population);
        ArgumentNullException.ThrowIfNull(parents);

        SelectionWeights weights = new SelectionWeights(population, context);
        double totalFitness = 0;
        for (int i = 0; i < population.Count; i++)
            totalFitness += weights.Get(population[i]);

        //If no entity has any weight, they are all equally likely
        if (totalFitness <= 0)
        {
            for (int i = 0; i < maxParents; i++)
                parents.Add(context.Random.Next(population.Count));

            return;
        }

        //The pointers are evenly spaced so that they cover the entire wheel
        double step = totalFitness / maxParents;
        double start = context.Random.NextDouble() * step;

        int first = parents.Count;
        double sum = 0;
        int index = 0;
        int selected = 0;

        for (int i = 0; i < maxParents; i++)
        {
            double pointer = start + (i * step);

            //Move to the first entity whose cumulative weight exceeds the pointer. Do the int comparison first for perf
            while (index < population.Count && sum <= pointer)
            {
                double weight = weights.Get(population[index]);
                sum += weight;

                //A pointer rounded up to the total passes every entity, so keep the last one that has a weight
                if (weight > 0)
                    selected = index;

                index++;
            }

            parents.Add(selected);
        }

        //The pointers select parents in population order, so an entity selected several times would be crossed with itself. Shuffle the selected parents.
        GeneHelper.Shuffle(parents, context.Random, first);
    }
}