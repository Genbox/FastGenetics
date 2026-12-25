using Genbox.FastGenetics.Termination;

namespace Genbox.FastGenetics.Engine;

/// <summary>The outcome of a run.</summary>
/// <typeparam name="TCandidate">The type of the solutions.</typeparam>
public sealed class OptimizationResult<TCandidate>
{
    internal OptimizationResult(TCandidate[] candidates, GenerationProgress statistics, TerminationReason reason, string terminationDetails)
    {
        TerminationDetails = terminationDetails ?? throw new ArgumentNullException(nameof(terminationDetails));
        Candidates = candidates ?? throw new ArgumentNullException(nameof(candidates));
        Statistics = statistics;
        TerminationReason = reason;
    }

    /// <summary>Gets the solutions, with the best first. They all have different genes. It is empty if no valid solution was found.</summary>
    public TCandidate[] Candidates { get; }

    /// <summary>Gets the final progress of the run.</summary>
    public GenerationProgress Statistics { get; }

    /// <summary>Gets a description of the condition that stopped the run.</summary>
    public string TerminationDetails { get; }

    /// <summary>Gets the reason the run stopped.</summary>
    public TerminationReason TerminationReason { get; }

    internal OptimizationResult<TResult> Map<TResult>(Converter<TCandidate, TResult> convert) => new OptimizationResult<TResult>(Array.ConvertAll(Candidates, convert), Statistics, TerminationReason, TerminationDetails);
}