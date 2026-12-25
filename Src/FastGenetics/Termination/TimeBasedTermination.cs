using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Termination;

/// <summary>Stops when a run has lasted for some time. The time is only checked between generations, so a slow generation can exceed the limit.</summary>
/// <param name="limit">The time limit.</param>
public sealed class TimeBasedTermination(TimeSpan limit) : ITermination
{
    /// <inheritdoc />
    public TerminationReason? Process(GenerationProgress statistics) => statistics.Duration >= limit ? TerminationReason.TimeLimit : null;

    /// <inheritdoc />
    public override string ToString() => $"{nameof(TimeBasedTermination)} ({limit})";
}