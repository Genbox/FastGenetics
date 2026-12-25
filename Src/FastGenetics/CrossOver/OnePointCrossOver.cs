using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.CrossOver;

/// <summary>Cuts both parents at the same random position and swaps the genes after it.</summary>
public sealed class OnePointCrossOver : ICrossOver
{
    /// <inheritdoc />
    public void Cross(Entity left, Entity right, Entity first, Entity second, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        int start = left.Genes.Length > 1 ? context.Random.Next(1, left.Genes.Length) : 0;
        PairCrossOver.SwapSegment(left, right, first, second, start, left.Genes.Length);
    }
}