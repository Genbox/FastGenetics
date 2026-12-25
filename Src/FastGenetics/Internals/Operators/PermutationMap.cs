using Genbox.FastGenetics.Abstracts;

namespace Genbox.FastGenetics.Internals.Operators;

// Maps the position of every gene in one parent to its position in the other.
internal sealed class PermutationMap
{
    private readonly Dictionary<IGene, int> _positions = new Dictionary<IGene, int>(GenomeComparer.Instance);
    private int[] _forward = [];
    private int _length;
    private int[] _reverse = [];

    internal Span<int> Forward => _forward.AsSpan(0, _length);
    internal Span<int> Reverse => _reverse.AsSpan(0, _length);

    internal void Build(IGene[] left, IGene[] right)
    {
        _length = left.Length;

        if (_forward.Length < _length)
        {
            _forward = new int[_length];
            _reverse = new int[_length];
        }

        _positions.Clear();

        for (int i = 0; i < _length; i++)
        {
            _positions.Add(left[i], i);
            _reverse[i] = -1;
        }

        for (int i = 0; i < _length; i++)
        {
            if (!_positions.TryGetValue(right[i], out int j) || _reverse[j] >= 0)
                throw new ArgumentException("Expected permutations of the same distinct genes.", nameof(right));

            _forward[i] = j;
            _reverse[j] = i;
        }
    }
}