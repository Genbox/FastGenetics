using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Internals.Operators;

internal static class PairCrossOver
{
    internal static void SwapSegment(Entity left, Entity right, Entity first, Entity second, int start, int end)
    {
        for (int i = 0; i < left.Genes.Length; i++)
        {
            bool swap = i >= start && i < end;
            first.SetGene(i, swap ? right.Genes[i] : left.Genes[i]);
            second.SetGene(i, swap ? left.Genes[i] : right.Genes[i]);
        }
    }

    internal static void Interpolate(IRealCrossOver crossOver, Entity left, Entity right, Entity first, Entity second, IRandom random)
    {
        for (int i = 0; i < left.Genes.Length; i++)
        {
            first.SetGene(i, left.Genes[i]);
            second.SetGene(i, right.Genes[i]);
            if (first.Genes[i] is not IRealGene a || second.Genes[i] is not IRealGene b)
                continue;

            double x = a.RealValue;
            double y = b.RealValue;
            if (x.CompareTo(y) == 0)
                continue;

            (double u, double v) = crossOver.Draw(random);
            a.RealValue = At(x, y, u);
            b.RealValue = At(x, y, v);
        }
    }

    private static double At(double x, double y, double t) => x < 0 != y < 0 ? (x * (1 - t)) + (y * t) : x + ((y - x) * t);
}