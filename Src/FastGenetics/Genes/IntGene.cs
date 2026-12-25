using System.Diagnostics;
using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Internals;

namespace Genbox.FastGenetics.Genes;

/// <summary>An integer gene. A mutation gives it a uniformly random value that is at least the minimum and less than the maximum.</summary>
[DebuggerDisplay("{Value}")]
public sealed class IntGene : Gene<int>, IReusableGene
{
    /// <summary>Creates an integer gene.</summary>
    /// <param name="name">The name of the gene.</param>
    /// <param name="value">The initial value. Must be at least <paramref name="min" /> and less than <paramref name="max" />.</param>
    /// <param name="min">The inclusive lower bound of mutated values.</param>
    /// <param name="max">The exclusive upper bound of mutated values. Must be greater than <paramref name="min" />.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="max" /> is not greater than <paramref name="min" />, or <paramref name="value" /> is outside the range.</exception>
    public IntGene(string name, int value, int min = int.MinValue, int max = int.MaxValue) : base(name, value)
    {
        if (max <= min)
            throw new ArgumentOutOfRangeException(nameof(max), max, "Must be greater than min.");

        if (value < min || value >= max)
            throw new ArgumentOutOfRangeException(nameof(value), value, "Must be at least min and less than max.");

        Min = min;
        Max = max;
    }

    /// <summary>Gets the inclusive lower bound of mutated values.</summary>
    public int Min { get; private set; }

    /// <summary>Gets the exclusive upper bound of mutated values.</summary>
    public int Max { get; private set; }

    /// <inheritdoc />
    public override void Mutate(IRandom rng)
    {
        ArgumentNullException.ThrowIfNull(rng);

        Value = rng.Next(Min, Max);
    }

    /// <inheritdoc />
    public override IGene Clone() => (IntGene)MemberwiseClone();

    bool IReusableGene.TryCopyFrom(IGene source)
    {
        if (source is not IntGene gene)
            return false;

        CopyFrom(gene);
        Min = gene.Min;
        Max = gene.Max;
        return true;
    }
}