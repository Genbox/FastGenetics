using Genbox.FastGenetics.Abstracts;

namespace Genbox.FastGenetics.Misc;

/// <summary>Random numbers from the xoshiro256++ generator. The same seed gives the same sequence on every platform and .NET version. It is not suitable for security, and an instance must not be used from several threads at once.</summary>
public sealed class XoshiroRandom : IRandom
{
    private ulong _a;
    private ulong _b;
    private ulong _c;
    private ulong _d;

    /// <summary>Creates a random number generator.</summary>
    /// <param name="seed">The seed. Every value is valid, including 0.</param>
    public XoshiroRandom(ulong seed)
    {
        _a = Expand(ref seed);
        _b = Expand(ref seed);
        _c = Expand(ref seed);
        _d = Expand(ref seed);
    }

    /// <inheritdoc />
    public double NextDouble() => (Draw() >> 11) * (1.0 / 9007199254740992.0);

    /// <inheritdoc />
    public int Next() => Next(int.MaxValue);

    /// <inheritdoc />
    public int Next(int max) => Next(0, max);

    /// <inheritdoc />
    public int Next(int min, int max)
    {
        if (min > max)
            throw new ArgumentOutOfRangeException(nameof(max));

        if (min == max)
            return min;

        // Multiply-high with rejection keeps non-power-of-two intervals unbiased.
        uint range = (uint)((long)max - min);
        ulong product = (Draw() >> 32) * range;

        if (unchecked((uint)product) < range)
        {
            uint threshold = unchecked(0U - range) % range;
            while (unchecked((uint)product) < threshold)
                product = (Draw() >> 32) * range;
        }

        return (int)(min + (long)(product >> 32));
    }

    private ulong Draw()
    {
        ulong result = unchecked(Rotate(_a + _d, 23) + _a);
        ulong t = _b << 17;
        _c ^= _a;
        _d ^= _b;
        _b ^= _c;
        _a ^= _d;
        _c ^= t;
        _d = Rotate(_d, 45);
        return result;
    }

    // SplitMix64, the seeding that the authors of xoshiro recommend.
    private static ulong Expand(ref ulong state)
    {
        unchecked
        {
            ulong z = state += 0x9E3779B97F4A7C15UL;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }
    }

    private static ulong Rotate(ulong value, int bits) => (value << bits) | (value >> (64 - bits));
}