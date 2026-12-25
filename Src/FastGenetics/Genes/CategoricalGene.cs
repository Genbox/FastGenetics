using Genbox.FastGenetics.Abstracts;

namespace Genbox.FastGenetics.Genes;

/// <summary>A gene that takes one of a fixed set of values. A mutation picks one of them with equal probability.</summary>
/// <typeparam name="T">The type of the values. It should be immutable, as copies of the gene share them.</typeparam>
public sealed class CategoricalGene<T> : Gene<T> where T : notnull
{
    private readonly T[] _choices;

    /// <summary>Creates a categorical gene.</summary>
    /// <param name="name">The name of the gene.</param>
    /// <param name="value">The initial value. Must be one of <paramref name="choices" />.</param>
    /// <param name="choices">The allowed values. Duplicates are ignored.</param>
    /// <exception cref="ArgumentException"><paramref name="choices" /> is empty, contains null or does not contain <paramref name="value" />.</exception>
    public CategoricalGene(string name, T value, params T[] choices) : base(name, value)
    {
        if (choices is not { Length: > 0 } || !choices.Contains(value) || Array.Exists(choices, static item => IsMissing(item)))
            throw new ArgumentException("Supply non-null choices including the initial value.", nameof(choices));

        _choices = choices.Distinct().ToArray();

        static bool IsMissing(object? item) => item == null;
    }

    /// <inheritdoc />
    public override void Mutate(IRandom rng)
    {
        ArgumentNullException.ThrowIfNull(rng);

        Value = _choices[rng.Next(_choices.Length)];
    }

    /// <inheritdoc />
    public override IGene Clone() => (IGene)MemberwiseClone();
}