using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals;
using Genbox.FastGenetics.Internals.Helpers;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.Mutation;

/// <summary>Moves each <see cref="Genes.DoubleGene" /> and <see cref="Genes.LogGene" /> independently with the configured probability. The size of the move is relative to the bounds of the gene, and small moves are more likely. Other genes are not changed.</summary>
public sealed class PolynomialMutation : IMutation, IOperatorTraits
{
    private readonly double _power;
    private readonly double _rate;

    /// <summary>Creates a polynomial mutation.</summary>
    /// <param name="mutationRate">The probability, from 0 to 1, that each gene mutates.</param>
    /// <param name="distributionIndex">How strongly small moves are favored. Must be finite and at least 0. Higher values give smaller moves.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="mutationRate" /> is not between 0 and 1, or <paramref name="distributionIndex" /> is not a finite number of at least 0.</exception>
    public PolynomialMutation(double mutationRate, double distributionIndex = 20)
    {
        _rate = Guard.Fraction(mutationRate);
        if (distributionIndex is < 0 or double.NaN or double.PositiveInfinity)
            throw new ArgumentOutOfRangeException(nameof(distributionIndex));

        _power = distributionIndex + 1;
    }

    /// <inheritdoc />
    public void Mutate(Entity entity, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        foreach (IGene gene in entity.Genes)
        {
            if (gene is IRealGene real && MutationHelper.ShouldMutate(_rate, context.Random))
                Perturb(real, context.Random.NextDouble());
        }
    }

    OperatorTraits IOperatorTraits.Traits => _rate > 0 ? OperatorTraits.NeedsRealGenes | OperatorTraits.ChangesValues : OperatorTraits.None;

    private void Perturb(IRealGene gene, double draw)
    {
        double min = gene.Lower;
        double max = gene.Upper;
        double width = max - min;

        // Nearby logarithmic bounds can round to the same value.
        if (width <= 0)
            return;

        double position = double.IsInfinity(width)
            ? ((gene.RealValue / 2) - (min / 2)) / ((max / 2) - (min / 2))
            : (gene.RealValue - min) / width;

        double u = draw < 0.5 ? 2 * draw : 2 * (1 - draw);
        double distance = draw < 0.5 ? 1 - position : position;
        double delta = 1 - Math.Pow(u + ((1 - u) * Math.Pow(distance, _power)), 1 / _power);
        gene.RealValue = GeneHelper.Sample(min, max, draw < 0.5 ? position - delta : position + delta);
    }
}