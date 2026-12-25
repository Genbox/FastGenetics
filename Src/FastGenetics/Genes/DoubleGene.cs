using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Internals;
using Genbox.FastGenetics.Internals.Helpers;

namespace Genbox.FastGenetics.Genes;

/// <summary>A real-valued gene with bounds. A mutation gives it a uniformly random value between them.</summary>
public sealed class DoubleGene : Gene<double>, IRealGene, IReusableGene
{
    /// <summary>Creates a real-valued gene.</summary>
    /// <param name="name">The name of the gene.</param>
    /// <param name="value">The initial value. Must be within the bounds.</param>
    /// <param name="min">The inclusive lower bound. Must be finite.</param>
    /// <param name="max">The inclusive upper bound. Must be finite and greater than <paramref name="min" />.</param>
    /// <exception cref="ArgumentOutOfRangeException">A bound is not finite, <paramref name="max" /> is not greater than <paramref name="min" />, or <paramref name="value" /> is outside the bounds.</exception>
    public DoubleGene(string name, double value, double min = 0, double max = 1) : base(name, value)
    {
        if (double.IsNaN(min) || double.IsInfinity(min))
            throw new ArgumentOutOfRangeException(nameof(min));

        if (!(max > min) || double.IsInfinity(max))
            throw new ArgumentOutOfRangeException(nameof(max));

        if (!(value >= min && value <= max))
            throw new ArgumentOutOfRangeException(nameof(value));

        Min = min;
        Max = max;
    }

    /// <summary>Gets the inclusive lower bound.</summary>
    public double Min { get; private set; }

    /// <summary>Gets the inclusive upper bound.</summary>
    public double Max { get; private set; }

    double IRealGene.Lower => Min;
    double IRealGene.Upper => Max;

    double IRealGene.RealValue
    {
        get => Value;
        set => Value = Math.Min(Max, Math.Max(Min, value));
    }

    /// <inheritdoc />
    public override void Mutate(IRandom rng)
    {
        ArgumentNullException.ThrowIfNull(rng);

        Value = GeneHelper.Sample(Min, Max, rng.NextDouble());
    }

    /// <inheritdoc />
    public override IGene Clone() => (DoubleGene)MemberwiseClone();

    bool IReusableGene.TryCopyFrom(IGene source)
    {
        if (source is not DoubleGene gene)
            return false;

        CopyFrom(gene);
        Min = gene.Min;
        Max = gene.Max;
        return true;
    }
}