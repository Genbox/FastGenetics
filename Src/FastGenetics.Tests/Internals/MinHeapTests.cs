using Genbox.FastGenetics.Internals.Run;

namespace Genbox.FastGenetics.Tests.Internals;

public sealed class MinHeapTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void Add_WithTiesAndNonfiniteScores_MatchesSortedSelection(int capacity)
    {
        ReadOnlySpan<double> choices = [double.NaN, double.NegativeInfinity, -1, 0, double.PositiveInfinity];
        List<double> expected = new List<double>(5);

        for (int code = 0; code < 3125; code++)
        {
            MinHeap<int> heap = new MinHeap<int>(capacity, EqualityComparer<int>.Default);
            expected.Clear();
            int remaining = code;

            for (int i = 0; i < 5; i++)
            {
                double score = choices[remaining % choices.Length];
                remaining /= choices.Length;
                Assert.Equal(!double.IsNaN(score) && (expected.Count < capacity || score > expected.Order().ElementAt(expected.Count - capacity)), heap.CanAccept(score));
                Assert.Equal(!double.IsNaN(score) && (expected.Count == 0 || score > expected.Max()), heap.Add(score, i));
                if (!double.IsNaN(score))
                    expected.Add(score);
            }

            expected.Sort();
            Assert.Equal(expected.TakeLast(capacity), heap.Entries.ToArray().Select(x => x.Item1).Order());

            for (int i = 0; i < heap.Entries.Length; i++)
            {
                (double value, int id) = heap.Entries[i];
                Assert.Equal(i, heap.Find(id));
                if (i > 0)
                    Assert.True(heap.Entries[(i - 1) / 2].Item1 <= value);
            }
        }
    }
}