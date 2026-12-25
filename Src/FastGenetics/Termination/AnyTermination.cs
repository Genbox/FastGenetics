using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.Termination;

/// <summary>Stops when at least one of its conditions is met. The reason comes from the first one that is met, in the order they are given.</summary>
/// <param name="conditions">The conditions to combine. Must contain at least one condition, and no null.</param>
public sealed class AnyTermination(params ITermination[] conditions) : ITermination
{
    private readonly CompositeTermination _conditions = new CompositeTermination(conditions);

    /// <inheritdoc />
    public TerminationReason? Process(GenerationProgress statistics) => Array.Find(_conditions.Process(statistics), static reason => reason != null);

    /// <inheritdoc />
    public override string ToString() => $"{nameof(AnyTermination)} ({_conditions})";
}