using System.Runtime.CompilerServices;

namespace Genbox.FastGenetics.Internals.Helpers;

internal static class Guard
{
    internal static double Fraction(double value, [CallerArgumentExpression(nameof(value))]string? name = null)
    {
        if (value is < 0 or > 1 or double.NaN)
            throw new ArgumentOutOfRangeException(name, value, "Must be between 0 and 1.");

        return value;
    }
}