using Genbox.FastGenetics.Misc;
using Genbox.FastGenetics.Tests.Code;

namespace Genbox.FastGenetics.Tests.Misc;

public sealed class XoshiroRandomTests
{
    [Fact]
    public void NextDouble_WithKnownSeeds_MatchesReferenceImplementations()
    {
        foreach (Stream stream in Vectors.Load<Document>("random").Streams)
        {
            ulong seed = Hex(stream.Seed);
            Assert.Equal(Units(stream.Xoshiro), Take(new XoshiroRandom(seed), 12));
        }
    }

    [Fact]
    public void Next_WithBounds_MatchesUnbiasedModel()
    {
        foreach (Stream stream in Vectors.Load<Document>("random").Streams)
        {
            ulong seed = Hex(stream.Seed);

            foreach (Bounded item in stream.Bounded)
            {
                long range = item.Range;
                XoshiroRandom random = new XoshiroRandom(seed);
                int low = range > int.MaxValue ? int.MinValue : -7;
                Assert.Equal(item.Xoshiro.Select(x => (int)(low + x)), item.Xoshiro.Select(_ => random.Next(low, (int)(low + range))));
            }
        }
    }

    [Fact]
    public void Next_WithSameSeed_RepeatsDrawsWithinExclusiveBounds()
    {
        XoshiroRandom first = new XoshiroRandom(0);
        XoshiroRandom second = new XoshiroRandom(0);

        for (int i = 0; i < 1000; i++)
        {
            int value = first.Next(int.MinValue, int.MaxValue);
            Assert.Equal(value, second.Next(int.MinValue, int.MaxValue));
            Assert.NotEqual(int.MaxValue, value);
            double draw = first.NextDouble();
            Assert.Equal(draw, second.NextDouble());
            Assert.InRange(draw, 0, Math.BitDecrement(1));
        }

        Assert.Equal(-10, first.Next(-10, -10));
        Assert.Throws<ArgumentOutOfRangeException>(() => first.Next(-1));
    }

    private static double[] Units(string[] outputs) => outputs.Select(x => (Hex(x) >> 11) * Math.Pow(2, -53)).ToArray();
    private static ulong Hex(string text) => Convert.ToUInt64(text, 16);
    private static double[] Take(XoshiroRandom random, int count) => Enumerable.Range(0, count).Select(_ => random.NextDouble()).ToArray();

    private sealed record Bounded(long Range, long[] Xoshiro);
    private sealed record Document(Stream[] Streams);
    private sealed record Stream(string Seed, string[] Xoshiro, Bounded[] Bounded);
}