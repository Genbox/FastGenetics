using Genbox.FastGenetics.Abstracts;

namespace Genbox.FastGenetics.Internals.Helpers;

internal static class GeneHelper
{
    // One wrap at most. Subtract the suffix before adding to avoid overflowing a large index.
    internal static int CircularIndex(int start, int offset, int length) => offset < length - start ? start + offset : offset - (length - start);

    internal static double Sample(double min, double max, double draw)
    {
        // The width can overflow for bounds of opposite signs.
        double value = min < 0 && max > 0 ? (min * (1 - draw)) + (max * draw) : min + ((max - min) * draw);
        return Math.Min(max, Math.Max(min, value));
    }

    internal static void Shuffle<T>(IList<T> list, IRandom random, int first = 0)
    {
        for (int i = list.Count - 1; i > first; i--)
        {
            int j = first + random.Next((i - first) + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}