using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Termination;

/// <summary>Stops when the best fitness reaches a target.</summary>
/// <param name="threshold">The target. The best fitness must be at least this value when maximizing, and at most this value when minimizing.</param>
public sealed class FitnessThresholdTermination(double threshold) : ITermination
{
    /// <inheritdoc />
    public TerminationReason? Process(GenerationProgress statistics)
    {
        bool reached = statistics.Goal == OptimizationGoal.Minimize ? statistics.BestFitness <= threshold : statistics.BestFitness >= threshold;
        return reached ? TerminationReason.FitnessThreshold : null;
    }

    /// <inheritdoc />
    public override string ToString() => $"{nameof(FitnessThresholdTermination)} ({threshold})";
}