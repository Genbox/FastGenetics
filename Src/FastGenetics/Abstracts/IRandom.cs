namespace Genbox.FastGenetics.Abstracts;

/// <summary>A source of random numbers. All randomness in a run comes from it, so a seeded implementation makes runs repeatable.</summary>
public interface IRandom
{
    /// <summary>Gets a random number that is at least 0 and less than 1.</summary>
    /// <returns>The random number.</returns>
    double NextDouble();

    /// <summary>Gets a random integer that is at least 0 and less than <see cref="int.MaxValue" />.</summary>
    /// <returns>The random integer.</returns>
    int Next();

    /// <summary>Gets a random integer that is at least 0 and less than a maximum.</summary>
    /// <param name="max">The exclusive upper bound. Must be at least 0. A value of 0 returns 0.</param>
    /// <returns>The random integer.</returns>
    int Next(int max);

    /// <summary>Gets a random integer that is at least a minimum and less than a maximum.</summary>
    /// <param name="min">The inclusive lower bound.</param>
    /// <param name="max">The exclusive upper bound. Must be at least <paramref name="min" />. When they are equal, the result is <paramref name="min" />.</param>
    /// <returns>The random integer.</returns>
    int Next(int min, int max);
}