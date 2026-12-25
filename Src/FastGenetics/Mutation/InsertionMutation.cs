using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Helpers;

namespace Genbox.FastGenetics.Mutation;

/// <summary>Moves a random gene to another position and shifts the genes between them. It keeps permutations valid.</summary>
/// <param name="mutationRate">The probability, from 0 to 1, that each entity mutates.</param>
public sealed class InsertionMutation(double mutationRate) : IMutation
{
    private readonly double _rate = Guard.Fraction(mutationRate);

    /// <inheritdoc />
    public void Mutate(Entity entity, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        MutationHelper.MutatePair(entity.Genes, _rate, context.Random, static (genes, first, last, random) =>
        {
            bool forward = random.Next(2) == 0;
            int from = forward ? first : last;
            int to = forward ? last : first;
            IGene moved = genes[from];
            Array.Copy(genes, forward ? first + 1 : first, genes, forward ? first : first + 1, last - first);
            genes[to] = moved;
        });
    }
}