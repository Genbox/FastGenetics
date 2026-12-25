using Genbox.FastGenetics.Abstracts;

namespace Genbox.FastGenetics.Internals.Helpers;

internal static class MutationHelper
{
    internal static bool ShouldMutate(double rate, IRandom random) => rate >= 1 || (rate > 0 && random.NextDouble() < rate);

    internal static void MutatePair(IGene[] genes, double rate, IRandom random, Action<IGene[], int, int, IRandom> mutate)
    {
        if (genes.Length < 2 || !ShouldMutate(rate, random))
            return;

        int first = random.Next(genes.Length);
        int second = random.Next(genes.Length - 1);
        if (second >= first)
            second++;

        mutate(genes, Math.Min(first, second), Math.Max(first, second), random);
    }
}