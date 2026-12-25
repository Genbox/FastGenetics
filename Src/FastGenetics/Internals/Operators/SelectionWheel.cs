using Genbox.FastGenetics.Abstracts;

namespace Genbox.FastGenetics.Internals.Operators;

// Draws indices in proportion to their weights.
internal sealed class SelectionWheel
{
    private int _count;
    private double[] _cumulative = [];
    private double _total;

    internal void Reset(int capacity)
    {
        _count = 0;
        _total = 0;
        if (_cumulative.Length < capacity)
            _cumulative = new double[capacity];
    }

    internal void Add(double weight)
    {
        _total += weight;
        _cumulative[_count++] = _total;
    }

    internal int Spin(IRandom random)
    {
        // Without any weight, all entries are equally likely.
        if (_total <= 0)
            return random.Next(_count);

        // Find the first cumulative weight greater than the draw. This skips entries without weight.
        double draw = random.NextDouble() * _total;
        int low = 0;
        int high = _count - 1;

        while (low < high)
        {
            int mid = low + ((high - low) / 2);
            if (_cumulative[mid] > draw)
                high = mid;
            else
                low = mid + 1;
        }

        return low;
    }
}