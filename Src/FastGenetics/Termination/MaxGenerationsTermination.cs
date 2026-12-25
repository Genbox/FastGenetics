using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Termination;

/// <summary>Stops after a number of generations.</summary>
/// <param name="maxGenerations">The number of generations. The initial population counts as the first one.</param>
public sealed class MaxGenerationsTermination(int maxGenerations) : ITermination
{
    /// <inheritdoc />
    public TerminationReason? Process(GenerationProgress statistics) => statistics.Generation >= maxGenerations ? TerminationReason.GenerationLimit : null;

    /// <inheritdoc />
    public override string ToString() => $"{nameof(MaxGenerationsTermination)} ({maxGenerations})";
}