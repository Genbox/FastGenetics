namespace Genbox.FastGenetics.Internals.Operators;

[Flags]
internal enum OperatorTraits
{
    None = 0,
    NeedsRealGenes = 1,
    NeedsBoolGenes = 2,
    NeedsPermutation = 4,
    ChangesValues = 8
}