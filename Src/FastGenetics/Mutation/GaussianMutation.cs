using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals;
using Genbox.FastGenetics.Internals.Helpers;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.Mutation;

/// <summary>Adds a normally distributed random number to each <see cref="Genes.DoubleGene" /> and <see cref="Genes.LogGene" /> independently with the configured probability. The result stays within the bounds of the gene. Other genes are not changed.</summary>
public sealed class GaussianMutation : IMutation, IOperatorTraits
{
    private readonly double _rate;
    private readonly double _standardDeviation;

    /// <summary>Creates a Gaussian mutation.</summary>
    /// <param name="mutationRate">The probability, from 0 to 1, that each gene mutates.</param>
    /// <param name="standardDeviation">The standard deviation of the added number. Must be finite and greater than 0. For <see cref="Genes.LogGene" />, it applies to the natural logarithm of the value.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="mutationRate" /> is not between 0 and 1, or <paramref name="standardDeviation" /> is not a finite number greater than 0.</exception>
    public GaussianMutation(double mutationRate, double standardDeviation)
    {
        _rate = Guard.Fraction(mutationRate);
        if (standardDeviation is <= 0 or double.NaN or double.PositiveInfinity)
            throw new ArgumentOutOfRangeException(nameof(standardDeviation));

        _standardDeviation = standardDeviation;
    }

    /// <inheritdoc />
    public void Mutate(Entity entity, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        foreach (IGene gene in entity.Genes)
        {
            if (gene is IRealGene real && MutationHelper.ShouldMutate(_rate, context.Random))
                real.RealValue += Sample(context.Random);
        }
    }

    OperatorTraits IOperatorTraits.Traits => _rate > 0 ? OperatorTraits.NeedsRealGenes | OperatorTraits.ChangesValues : OperatorTraits.None;

    private double Sample(IRandom random)
    {
        // Box-Muller with a positive logarithm argument even when the draw is zero.
        double normal = Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble());
        return normal * _standardDeviation;
    }
}