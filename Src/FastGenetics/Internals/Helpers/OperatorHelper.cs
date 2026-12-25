using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.Internals.Helpers;

internal static class OperatorHelper
{
    // Custom operators have no traits, so they are trusted.
    internal static OperatorTraits Traits(object? value) => value is IOperatorTraits item ? item.Traits : OperatorTraits.None;
}