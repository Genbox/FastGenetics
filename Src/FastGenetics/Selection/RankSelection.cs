using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.Selection;

/// <summary>
/// Rank Selection is a selection method in genetic algorithms where individuals are ranked by fitness rather than selected based on raw fitness values. The selection probability is determined by rank instead of absolute fitness, ensuring a fairer selection pressure and preventing dominance by
/// a few extremely fit individuals.
/// </summary>
public sealed class RankSelection : ISelection
{
    private readonly SelectionWheel _wheel = new SelectionWheel();

    /// <inheritdoc />
    public void Process(StaticArray<Entity> population, List<int> parents, int maxParents, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(population);
        ArgumentNullException.ThrowIfNull(parents);

        FitnessOrder.Entry[] indices = context.Order.Best(population, context);

        int count = population.Count;
        _wheel.Reset(count);
        for (int i = 0; i < count; i++)
            _wheel.Add(count - i);

        for (int i = 0; i < maxParents; i++)
            parents.Add(indices[_wheel.Spin(context.Random)].Index);
    }
}