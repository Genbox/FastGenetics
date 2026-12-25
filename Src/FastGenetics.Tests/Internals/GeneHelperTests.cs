using Genbox.FastGenetics.Internals.Helpers;
using Genbox.FastGenetics.Tests.Code;

namespace Genbox.FastGenetics.Tests.Internals;

public sealed class GeneHelperTests
{
    [Theory]
    [InlineData(1)]
    [InlineData((1 << 30) + 1)]
    [InlineData(int.MaxValue)]
    public void CircularIndex_AcrossWrap_MatchesWidenedArithmetic(int length)
    {
        foreach (int start in new[] { 0, length / 2, length - 1, length })
        {
            foreach (int offset in new[] { 0, length / 2, length - 1 })
                Assert.Equal(((long)start + offset) % length, GeneHelper.CircularIndex(start, offset, length));
        }
    }

    [Fact]
    public void Shuffle_WithFirstIndex_LeavesEarlierItems()
    {
        List<int> items = [1, 2, 3, 4, 5];
        ScriptedRandom random = new ScriptedRandom([], [0, 0]);
        GeneHelper.Shuffle(items, random, 2);
        Assert.Equal([1, 2, 4, 5, 3], items);
        Assert.True(random.Exhausted);
    }
}