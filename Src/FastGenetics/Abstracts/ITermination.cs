using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Termination;

namespace Genbox.FastGenetics.Abstracts;

/// <summary>Decides when a run stops.</summary>
public interface ITermination
{
    /// <summary>Checks the condition. The engine calls it after a completed generation, unless the evaluation budget is already used up. A condition that keeps state must clear it when <see cref="GenerationProgress.Generation" /> is 1, as that starts a new run.</summary>
    /// <param name="statistics">The progress of the run so far.</param>
    /// <returns>The reason to stop the run, or null to continue.</returns>
    TerminationReason? Process(GenerationProgress statistics);
}