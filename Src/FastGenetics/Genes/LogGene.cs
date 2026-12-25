using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Internals;

namespace Genbox.FastGenetics.Genes;

/// <summary>A positive real-valued gene that is searched on a logarithmic scale, so that every order of magnitude is equally likely. It suits values such as learning rates.</summary>
public sealed class LogGene : Gene<double>, IRealGene
{
    /// <summary>Creates a logarithmic gene.</summary>
    /// <param name="name">The name of the gene.</param>
    /// <param name="value">The initial value. Must be within the bounds.</param>
    /// <param name="minimum">The inclusive lower bound. Must be greater than 0.</param>
    /// <param name="maximum">The inclusive upper bound. Must be finite and greater than <paramref name="minimum" />.</param>
    /// <exception cref="ArgumentException">The bounds are not valid, or <paramref name="value" /> is outside them.</exception>
    public LogGene(string name, double value, double minimum, double maximum) : base(name, value)
    {
        if (!(minimum > 0 && minimum <= value && value <= maximum && maximum > minimum) || double.IsInfinity(maximum))
            throw new ArgumentException("Expected finite positive logarithmic bounds containing the initial value.", nameof(value));

        Minimum = minimum;
        Maximum = maximum;
    }

    /// <summary>Gets the inclusive lower bound.</summary>
    public double Minimum { get; }

    /// <summary>Gets the inclusive upper bound.</summary>
    public double Maximum { get; }

    double IRealGene.Lower => Math.Log(Minimum);
    double IRealGene.Upper => Math.Log(Maximum);

    double IRealGene.RealValue
    {
        get => Math.Log(Value);
        set => Value = Math.Min(Maximum, Math.Max(Minimum, Math.Exp(value)));
    }

    /// <inheritdoc />
    public override void Mutate(IRandom rng)
    {
        if (rng == null)
            throw new ArgumentNullException(nameof(rng));

        IRealGene real = this;
        real.RealValue = real.Lower + (rng.NextDouble() * (real.Upper - real.Lower));
    }

    /// <inheritdoc />
    public override IGene Clone() => (LogGene)MemberwiseClone();
}