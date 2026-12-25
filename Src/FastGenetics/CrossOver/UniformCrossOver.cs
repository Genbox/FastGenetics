using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.CrossOver;

/// <summary>Swaps each gene between both parents with a probability of one half.</summary>
public sealed class UniformCrossOver : ICrossOver
{
    /// <inheritdoc />
    public void Cross(Entity left, Entity right, Entity first, Entity second, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        for (int i = 0; i < left.Genes.Length; i++)
        {
            bool swap = context.Random.Next(2) != 0;
            first.SetGene(i, swap ? right.Genes[i] : left.Genes[i]);
            second.SetGene(i, swap ? left.Genes[i] : right.Genes[i]);
        }
    }
}