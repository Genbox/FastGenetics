using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.CrossOver;

/// <summary>Combines two permutations so that every gene keeps the position it has in one of the parents (CX). Both parents must contain the same distinct genes.</summary>
public sealed class CycleCrossOver : ICrossOver, IOperatorTraits
{
    private readonly PermutationMap _map = new PermutationMap();

    /// <inheritdoc />
    public void Cross(Entity left, Entity right, Entity first, Entity second, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        _map.Build(left.Genes, right.Genes);
        Span<int> forward = _map.Forward;
        bool swap = false;

        for (int start = 0; start < left.Genes.Length; start++)
        {
            if (forward[start] < 0)
                continue;

            int i = start;

            do
            {
                first.SetGene(i, swap ? right.Genes[i] : left.Genes[i]);
                second.SetGene(i, swap ? left.Genes[i] : right.Genes[i]);
                int next = forward[i];
                forward[i] = -1;
                i = next;
            } while (i != start);

            swap = !swap;
        }
    }

    OperatorTraits IOperatorTraits.Traits => OperatorTraits.NeedsPermutation;
}