using Genbox.FastGenetics.Abstracts;

namespace Genbox.FastGenetics.Tests.Code;

/// <summary>Always returns the largest value each call allows. Used in tests.</summary>
internal sealed class MaxRandom : IRandom
{
    private MaxRandom() {}

    internal static MaxRandom Instance { get; } = new MaxRandom();

    public double NextDouble() => 1 - (1.0 / (1L << 53));
    public int Next() => int.MaxValue - 1;
    public int Next(int max) => max > 0 ? max - 1 : 0;
    public int Next(int min, int max) => max > min ? max - 1 : min;
}