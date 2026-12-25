using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.CrossOver;

/// <summary>Gives the children values between those of their parents, with a new random mix for each gene. It only combines <see cref="Genes.DoubleGene" /> and <see cref="Genes.LogGene" />. Other genes are copied.</summary>
public sealed class ArithmeticCrossOver : ICrossOver, IRealCrossOver
{
    /// <inheritdoc />
    public void Cross(Entity left, Entity right, Entity first, Entity second, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        PairCrossOver.Interpolate(this, left, right, first, second, context.Random);
    }

    OperatorTraits IOperatorTraits.Traits => OperatorTraits.NeedsRealGenes;

    (double First, double Second) IRealCrossOver.Draw(IRandom random)
    {
        double t = random.NextDouble();
        return (t, 1 - t);
    }
}