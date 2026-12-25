using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;
using Genbox.FastGenetics.Internals.Helpers;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.Mutation;

/// <summary>Inverts each <see cref="BoolGene" /> independently with the configured probability. Other genes are not changed.</summary>
/// <param name="mutationRate">The probability, from 0 to 1, that each gene is inverted.</param>
public sealed class BitFlipMutation(double mutationRate) : IMutation, IOperatorTraits
{
    private readonly double _rate = Guard.Fraction(mutationRate);

    /// <inheritdoc />
    public void Mutate(Entity entity, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        foreach (IGene gene in entity.Genes)
        {
            if (gene is BoolGene bit && MutationHelper.ShouldMutate(_rate, context.Random))
                bit.Value = !bit.Value;
        }
    }

    OperatorTraits IOperatorTraits.Traits => _rate > 0 ? OperatorTraits.NeedsBoolGenes | OperatorTraits.ChangesValues : OperatorTraits.None;
}