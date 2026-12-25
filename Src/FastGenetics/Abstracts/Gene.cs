using System.Globalization;
using Convert = System.Convert;

namespace Genbox.FastGenetics.Abstracts;

/// <summary>Base class for a gene with a single value. Two genes of the same value type are equal when their names and values match.</summary>
/// <typeparam name="T">The type of the value.</typeparam>
/// <param name="name">The name of the gene.</param>
/// <param name="value">The initial value.</param>
public abstract class Gene<T>(string name, T value) : IGene
{
    /// <summary>Gets or sets the current value. Setting it does not check any bounds the gene has.</summary>
    public T Value { get; set; } = value;

    /// <inheritdoc />
    public string Name { get; private set; } = name;

    /// <inheritdoc />
    public abstract void Mutate(IRandom rng);

    /// <inheritdoc />
    public abstract IGene Clone();

    /// <inheritdoc />
    public int GetValueHashCode() => unchecked((StringComparer.Ordinal.GetHashCode(Name) * 397) ^ (Value?.GetHashCode() ?? 0));

    /// <inheritdoc />
    public bool HasSameValue(IGene other) => other is Gene<T> gene && string.Equals(Name, gene.Name, StringComparison.Ordinal) && EqualityComparer<T>.Default.Equals(Value, gene.Value);

    internal void CopyFrom(Gene<T> source)
    {
        Name = source.Name;
        Value = source.Value;
    }

    /// <inheritdoc />
    public override string ToString() => Name + ": " + Convert.ToString(Value, CultureInfo.InvariantCulture);
}