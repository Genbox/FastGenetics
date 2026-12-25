using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.CrossOver;

/// <summary>Swaps the genes in a random range between both parents.</summary>
public sealed class TwoPointCrossOver : ICrossOver
{
    /// <inheritdoc />
    public void Cross(Entity left, Entity right, Entity first, Entity second, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        int start = context.Random.Next(left.Genes.Length - 1);
        int end = context.Random.Next(start + 1, start == 0 ? left.Genes.Length : left.Genes.Length + 1);
        PairCrossOver.SwapSegment(left, right, first, second, start, end);
    }
}