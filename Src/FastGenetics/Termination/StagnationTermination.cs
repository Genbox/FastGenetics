using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Termination;

/// <summary>Stops when the best fitness has not improved for a number of generations. Any improvement, however small, restarts the count.</summary>
/// <param name="maxGenerations">The number of generations without improvement.</param>
public sealed class StagnationTermination(int maxGenerations) : ITermination
{
    /// <inheritdoc />
    public TerminationReason? Process(GenerationProgress statistics) => statistics.StagnantGenerations >= maxGenerations ? TerminationReason.Stagnation : null;

    /// <inheritdoc />
    public override string ToString() => $"{nameof(StagnationTermination)} (stagnant generations >= {maxGenerations})";
}