using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.CrossOver;

/// <summary>Gives the children random values from a range that extends past the values of their parents (BLX-alpha). It only combines <see cref="Genes.DoubleGene" /> and <see cref="Genes.LogGene" />. Other genes are copied.</summary>
public sealed class BlendCrossOver : ICrossOver, IRealCrossOver
{
    private readonly double _alpha;

    /// <summary>Creates a blend crossover.</summary>
    /// <param name="alpha">How far the range extends past each parent, as a fraction of the distance between them. Must be finite and at least 0.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="alpha" /> is not a finite number of at least 0.</exception>
    public BlendCrossOver(double alpha = 0.5)
    {
        if (alpha is < 0 or double.NaN or double.PositiveInfinity)
            throw new ArgumentOutOfRangeException(nameof(alpha));

        _alpha = alpha;
    }

    /// <inheritdoc />
    public void Cross(Entity left, Entity right, Entity first, Entity second, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        PairCrossOver.Interpolate(this, left, right, first, second, context.Random);
    }

    OperatorTraits IOperatorTraits.Traits => OperatorTraits.NeedsRealGenes;

    (double First, double Second) IRealCrossOver.Draw(IRandom random) => (Sample(random.NextDouble()), Sample(random.NextDouble()));

    private double Sample(double t) => t + (_alpha * ((2 * t) - 1));
}