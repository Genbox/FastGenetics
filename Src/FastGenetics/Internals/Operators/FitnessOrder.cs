using System.Runtime.InteropServices;
using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Internals.Operators;

internal sealed class FitnessOrder
{
    private Entry[] _entries = [];

    internal Entry[] Best(StaticArray<Entity> population, EvolutionContext context)
    {
        int count = population.Count;
        if (_entries.Length < count)
            _entries = new Entry[count];

        for (int i = 0; i < count; i++)
            _entries[i] = new Entry(i, context.Score(population[i]));

        Array.Sort(_entries, 0, count);
        return _entries;
    }

    [StructLayout(LayoutKind.Auto)]
    internal readonly record struct Entry : IComparable<Entry>
    {
        internal Entry(int index, double score)
        {
            Index = index;
            Score = score;
        }

        internal int Index { get; }
        private double Score { get; }

        public int CompareTo(Entry other)
        {
            int order = other.Score.CompareTo(Score);
            return order != 0 ? order : Index.CompareTo(other.Index);
        }
    }
}