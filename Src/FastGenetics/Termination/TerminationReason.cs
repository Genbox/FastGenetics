namespace Genbox.FastGenetics.Termination;

/// <summary>The reason a run stopped.</summary>
public enum TerminationReason
{
    /// <summary>The run used all evaluations allowed by <see cref="Engine.EvolutionOptions.MaxEvaluations" />.</summary>
    EvaluationBudget,

    /// <summary>The run reached its number of generations.</summary>
    GenerationLimit,

    /// <summary>The run reached its time limit.</summary>
    TimeLimit,

    /// <summary>The best fitness reached the target.</summary>
    FitnessThreshold,

    /// <summary>The best fitness did not improve for too many generations.</summary>
    Stagnation,

    /// <summary>A custom or combined condition was met. See <see cref="Engine.OptimizationResult{TCandidate}.TerminationDetails" />.</summary>
    Condition
}