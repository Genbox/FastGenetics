using Genbox.FastGenetics.Abstracts;

namespace Genbox.FastGenetics.Tests.Code;

/// <summary>Always returns the smallest value each call allows. Used in tests.</summary>
internal sealed class MinRandom : IRandom
{
    private MinRandom() {}

    internal static MinRandom Instance { get; } = new MinRandom();

    public double NextDouble() => 0;
    public int Next() => 0;
    public int Next(int max) => 0;
    public int Next(int min, int max) => min;
}