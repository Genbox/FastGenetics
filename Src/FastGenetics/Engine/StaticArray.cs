using System.Collections;

namespace Genbox.FastGenetics.Engine;

/// <summary>A list with a fixed capacity that gives access to its items by reference. The engine uses it for populations.</summary>
/// <typeparam name="T">The type of the items.</typeparam>
/// <param name="capacity">The largest number of items.</param>
public sealed class StaticArray<T>(int capacity) : IEnumerable<T> where T : struct
{
    private readonly T[] _array = new T[capacity];

    /// <summary>Gets the number of items.</summary>
    public int Count { get; private set; }

    /// <summary>Gets a reference to the item at an index below <see cref="Count" />.</summary>
    /// <param name="index">The index of the item.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index" /> is negative or not less than <see cref="Count" />.</exception>
    public ref T this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index), index, "Must be at least 0 and less than Count.");

            return ref _array[index];
        }
    }

    internal T[] Buffer => _array;

    /// <inheritdoc />
    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < Count; i++)
            yield return _array[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>Adds an item after the last item.</summary>
    /// <param name="item">The item to add.</param>
    /// <exception cref="InvalidOperationException">The array is full.</exception>
    public void Add(T item)
    {
        NextSlot(0) = item;
        Count++;
    }

    internal ref T NextSlot(int offset)
    {
        if (offset >= _array.Length - Count)
            throw new InvalidOperationException("The array is full.");

        return ref _array[Count + offset];
    }

    /// <summary>Removes items from the end until at most a number of them remain.</summary>
    /// <param name="count">The largest number of items to keep.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count" /> is negative.</exception>
    public void TrimTo(int count)
    {
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        Count = Math.Min(Count, count);
    }
}