namespace Genbox.FastGenetics.Internals.Run;

/// <summary>Fixed-capacity min-heap of scored items. The lowest score is at the root; when full, adding a higher score replaces the root.</summary>
internal sealed class MinHeap<T>(int capacity, IEqualityComparer<T> comparer) where T : notnull
{
    private readonly Dictionary<T, int>? _indices = capacity < 32 ? null : new Dictionary<T, int>(capacity, comparer);
    private readonly (double, T)[] _items = new (double, T)[capacity];
    private double _bestFitness = double.NegativeInfinity;
    private int _count;

    internal T? Best { get; private set; }
    internal ReadOnlySpan<(double, T)> Entries => _items.AsSpan(0, _count);

    internal int Find(T value)
    {
        if (_indices != null)
            return _indices.TryGetValue(value, out int index) ? index : -1;

        for (int i = 0; i < _count; i++)
        {
            if (comparer.Equals(_items[i].Item2, value))
                return i;
        }

        return -1;
    }

    internal bool CanAccept(double key) => !double.IsNaN(key) && (_count < capacity || key > _items[0].Item1);

    /// <summary>Adds a scored item. Below capacity it is inserted; when full, it replaces the root if <paramref name="key" /> exceeds the root's score.</summary>
    /// <returns><see langword="true" /> if <paramref name="key" /> exceeds every score added so far; otherwise, <see langword="false" />.</returns>
    internal bool Add(double key, T value, Func<T?, T, T>? copy = null)
    {
        if (!CanAccept(key))
            return false;

        bool improved = _count == 0 || key > _bestFitness;

        // Retire the old key before the copy callback reuses its buffer.
        if (_count == capacity)
            _indices?.Remove(_items[0].Item2);

        if (copy != null)
            value = copy(_count == capacity ? _items[0].Item2 : default, value);

        if (_count < capacity)
        {
            _items[_count] = (key, value);
            _indices?.Add(value, _count);
            MoveUp(_count);
            _count++;
        }
        else
        {
            _items[0] = (key, value);
            _indices?.Add(value, 0);
            MoveDown(0);
        }

        if (improved)
        {
            Best = value;
            _bestFitness = key;
        }

        return improved;
    }

    internal bool Improve(int index, double key, T value)
    {
        _items[index] = (key, value);
        MoveDown(index);
        if (key <= _bestFitness)
            return false;

        Best = value;
        _bestFitness = key;
        return true;
    }

    private void MoveUp(int i)
    {
        while (i > 0)
        {
            int parent = (i - 1) / 2;

            if (_items[i].Item1 >= _items[parent].Item1)
                break;

            Swap(i, parent);
            i = parent;
        }
    }

    private void MoveDown(int i)
    {
        while (i < _count / 2)
        {
            int left = (2 * i) + 1;
            int right = (2 * i) + 2;
            int smallest = i;

            if (_items[left].Item1 < _items[smallest].Item1)
                smallest = left;

            if (right < _count && _items[right].Item1 < _items[smallest].Item1)
                smallest = right;

            if (smallest == i)
                break;

            Swap(i, smallest);
            i = smallest;
        }
    }

    private void Swap(int i, int j)
    {
        (_items[i], _items[j]) = (_items[j], _items[i]);
        if (_indices == null)
            return;

        _indices[_items[i].Item2] = i;
        _indices[_items[j].Item2] = j;
    }
}