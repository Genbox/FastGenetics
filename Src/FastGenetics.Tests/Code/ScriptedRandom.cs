using Genbox.FastGenetics.Abstracts;

namespace Genbox.FastGenetics.Tests.Code;

// Returns the listed draws and rejects a draw outside the requested range. Used in tests.
internal sealed class ScriptedRandom(double[] units, int[] indices) : IRandom
{
    private int _index;
    private int _unit;

    internal bool Exhausted => _unit == units.Length && _index == indices.Length;

    public int Next() => Next(0, int.MaxValue);
    public int Next(int maxValue) => Next(0, maxValue);

    public int Next(int minValue, int maxValue)
    {
        int value = indices[_index++];
        Assert.InRange(value, minValue, maxValue - 1);
        return value;
    }

    public double NextDouble() => units[_unit++];
}