using System.Diagnostics.CodeAnalysis;
using Genbox.FastGenetics.Abstracts;

namespace Genbox.FastGenetics.Misc;

/// <summary>Random numbers from <see cref="Random" />. The sequence for a seed can differ between .NET versions. Use <see cref="XoshiroRandom" /> when runs must be repeatable everywhere.</summary>
/// <param name="seed">The seed. A value of 0 gives a different sequence each time.</param>
[SuppressMessage("Security", "CA5394:Do not use insecure randomness", Justification = "The generator search uses non-security-sensitive pseudo-randomness.")]
public sealed class DefaultRandom(int seed = 0) : IRandom
{
#pragma warning disable S2245 // Pseudo-randomness is intentional for non-security-sensitive generator search.
    private readonly Random _random = seed == 0 ? new Random() : new Random(seed);
#pragma warning restore S2245

    /// <inheritdoc />
    public double NextDouble() => _random.NextDouble();

    /// <inheritdoc />
    public int Next() => _random.Next();

    /// <inheritdoc />
    public int Next(int max) => _random.Next(max);

    /// <inheritdoc />
    public int Next(int min, int max) => _random.Next(min, max);
}