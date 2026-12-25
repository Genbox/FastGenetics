using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.CrossOver;

/// <summary>Combines two permutations by keeping a range from one parent and as many positions as possible from the other (PMX). Both parents must contain the same distinct genes.</summary>
public sealed class PartiallyMappedCrossOver : ICrossOver, IOperatorTraits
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
        for (int i = 0; i < segment.Length; i++)
        {
            if (i >= start && i < end)
            {
                child.SetGene(i, segment[i]);
                continue;
            }

            int j = i;
            while (map[j] >= start && map[j] < end)
                j = map[j];

            child.SetGene(i, donor[j]);
        }
    }
}