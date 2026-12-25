using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Helpers;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.Selection;

/// <summary>Selects from the top performers.</summary>
public sealed class EliteSelection : ISelection
{
    private readonly double _topPercent;

    /// <summary>Selects from the top performers.</summary>
    /// <param name="topPercent">The fraction of the population to select from, from 0 to 1.</param>
    public EliteSelection(double topPercent)
    {
        _topPercent = Guard.Fraction(topPercent);
    }

    /// <inheritdoc />
    public void Process(StaticArray<Entity> population, List<int> parents, int maxParents, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(population);
        ArgumentNullException.ThrowIfNull(parents);

        //We only want N percent
        int number = Math.Min((int)(population.Count * _topPercent), maxParents);
        if (number == 0)
            return;

        FitnessOrder.Entry[] indices = context.Order.Best(population, context);

        for (int i = 0; i < number; i++)
            parents.Add(indices[i].Index);
    }
}