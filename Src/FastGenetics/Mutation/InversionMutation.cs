using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Helpers;

namespace Genbox.FastGenetics.Mutation;

/// <summary>Reverses the order of the genes in a random range. It keeps permutations valid.</summary>
/// <param name="mutationRate">The probability, from 0 to 1, that each entity mutates.</param>
public sealed class InversionMutation(double mutationRate) : IMutation
{
    private readonly double _rate = Guard.Fraction(mutationRate);

    /// <inheritdoc />
    public void Mutate(Entity entity, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        MutationHelper.MutatePair(entity.Genes, _rate, context.Random, static (genes, first, last, _) => Array.Reverse(genes, first, (last - first) + 1));
    }
}