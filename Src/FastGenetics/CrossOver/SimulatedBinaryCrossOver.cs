using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.CrossOver;

/// <summary>Gives the children values around those of their parents, where values close to a parent are more likely (SBX). It only combines <see cref="Genes.DoubleGene" /> and <see cref="Genes.LogGene" />. Other genes are copied.</summary>
public sealed class SimulatedBinaryCrossOver : ICrossOver, IRealCrossOver
{
    private readonly double _exponent;

    /// <summary>Creates a simulated binary crossover.</summary>
    /// <param name="distributionIndex">How close the children stay to their parents. Must be finite and at least 0. Higher values keep them closer.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="distributionIndex" /> is not a finite number of at least 0.</exception>
    public SimulatedBinaryCrossOver(double distributionIndex = 15)
    {
        if (distributionIndex is < 0 or double.NaN or double.PositiveInfinity)
            throw new ArgumentOutOfRangeException(nameof(distributionIndex));

        _exponent = 1 / (distributionIndex + 1);
    }

    /// <inheritdoc />
    public void Cross(Entity left, Entity right, Entity first, Entity second, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        PairCrossOver.Interpolate(this, left, right, first, second, context.Random);
    }

    OperatorTraits IOperatorTraits.Traits => OperatorTraits.NeedsRealGenes;

    (double First, double Second) IRealCrossOver.Draw(IRandom random)
    {
        double u = random.NextDouble();
        double beta = Math.Pow(u <= 0.5 ? 2 * u : 0.5 / (1 - u), _exponent);
        return (0.5 * (1 - beta), 0.5 * (1 + beta));
    }
}