namespace Genbox.FastGenetics.Internals.Operators;

// Built-in operators describe themselves, so the engine never has to list them.
internal interface IOperatorTraits
{
    OperatorTraits Traits { get; }
}