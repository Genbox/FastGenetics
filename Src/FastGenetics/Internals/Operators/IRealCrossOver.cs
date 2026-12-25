using Genbox.FastGenetics.Abstracts;

namespace Genbox.FastGenetics.Internals.Operators;

internal interface IRealCrossOver : IOperatorTraits
{
    (double First, double Second) Draw(IRandom random);
}