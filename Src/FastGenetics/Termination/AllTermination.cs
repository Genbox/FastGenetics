using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.Termination;

/// <summary>Stops when all of its conditions are met after the same generation. The reason is always <see cref="TerminationReason.Condition" />.</summary>
/// <param name="conditions">The conditions to combine. Must contain at least one condition, and no null.</param>
public sealed class AllTermination(params ITermination[] conditions) : ITermination
{
    private readonly CompositeTermination _conditions = new CompositeTermination(conditions);

    /// <inheritdoc />
    public TerminationReason? Process(GenerationProgress statistics) => Array.TrueForAll(_conditions.Process(statistics), static reason => reason != null) ? TerminationReason.Condition : null;

    /// <inheritdoc />
    public override string ToString() => $"{nameof(AllTermination)} ({_conditions})";
}