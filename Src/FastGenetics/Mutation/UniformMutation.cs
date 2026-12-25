using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Helpers;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.Mutation;

/// <summary>Mutates each gene independently with the configured probability.</summary>
/// <param name="mutationRate">The probability, from 0 to 1, that each gene mutates.</param>
public sealed class UniformMutation(double mutationRate) : IMutation, IOperatorTraits
{
    private readonly double _rate = Guard.Fraction(mutationRate);

    /// <inheritdoc />
    public void Mutate(Entity entity, EvolutionContext context) => Apply(entity, context, _rate);

    OperatorTraits IOperatorTraits.Traits => _rate > 0 ? OperatorTraits.ChangesValues : OperatorTraits.None;

    internal static void Apply(Entity entity, EvolutionContext context, double mutationRate)
    {
        ArgumentNullException.ThrowIfNull(context);

        foreach (IGene gene in entity.Genes)
        {
            if (MutationHelper.ShouldMutate(mutationRate, context.Random))
                gene.Mutate(context.Random);
        }
    }
}