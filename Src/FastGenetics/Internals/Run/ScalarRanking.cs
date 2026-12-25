using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Internals.Run;

internal sealed class ScalarRanking(EvolutionContext context) : IComparer<int>
{
    private int[] _order = [];
    private StaticArray<Entity> _rows = null!;

    public int Compare(int x, int y)
    {
        ref Entity a = ref _rows[x];
        ref Entity b = ref _rows[y];
        if (double.IsNaN(a.Fitness) || double.IsNaN(b.Fitness))
            return double.IsNaN(a.Fitness).CompareTo(double.IsNaN(b.Fitness));

        int order = a.Violation.CompareTo(b.Violation);
        return order != 0 ? order : context.Orient(b.Fitness).CompareTo(context.Orient(a.Fitness));
    }

    internal void Rank(StaticArray<Entity> population)
    {
        int count = population.Count;

        if (_order.Length < count)
            _order = new int[count];

        _rows = population;
        for (int i = 0; i < count; i++)
            _order[i] = i;

        Array.Sort(_order, 0, count, this);
        double penalty = (count + 1.0) * (count + 1.0);
        int rank = 0;

        for (int i = 0; i < count; i++)
        {
            int index = _order[i];
            if (i > 0 && Compare(_order[i - 1], index) != 0)
                rank++;

            ref Entity entity = ref population[index];
            double divisor = entity.Violation > 0 ? penalty : 1;
            entity.Rank = double.IsNaN(entity.Fitness) ? double.NaN : (count - rank) / divisor;
        }
    }
}