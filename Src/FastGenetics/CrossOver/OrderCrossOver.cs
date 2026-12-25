using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Helpers;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.CrossOver;

/// <summary>Combines two permutations by keeping a range from one parent and adding the remaining genes in the order of the other (OX). Both parents must contain the same distinct genes.</summary>
public sealed class OrderCrossOver : ICrossOver, IOperatorTraits
{
    private readonly PermutationMap _map = new PermutationMap();

    /// <inheritdoc />
    public void Cross(Entity left, Entity right, Entity first, Entity second, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        _map.Build(left.Genes, right.Genes);
        int start = context.Random.Next(left.Genes.Length);
        int end = context.Random.Next(start + 1, left.Genes.Length + 1);
        Fill(left.Genes, right.Genes, first, _map.Forward, start, end);
        Fill(right.Genes, left.Genes, second, _map.Reverse, start, end);
    }

    OperatorTraits IOperatorTraits.Traits => OperatorTraits.NeedsPermutation;

    private static void Fill(IGene[] segment, IGene[] donor, Entity child, ReadOnlySpan<int> map, int start, int end)
    {
        for (int i = start; i < end; i++)
            child.SetGene(i, segment[i]);

        int next = end % donor.Length;

        for (int i = 0; i < donor.Length; i++)
        {
            int index = GeneHelper.CircularIndex(end, i, donor.Length);
            if (map[index] >= start && map[index] < end)
                continue;

            child.SetGene(next, donor[index]);
            next = (next + 1) % donor.Length;
        }
    }
}