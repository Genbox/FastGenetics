namespace Genbox.FastGenetics.Engine;

/// <summary>Whether a high or a low fitness is better.</summary>
public enum OptimizationGoal
{
    /// <summary>A higher fitness is better.</summary>
    Maximize,

    /// <summary>A lower fitness is better.</summary>
    Minimize
}