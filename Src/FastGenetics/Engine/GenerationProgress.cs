using System.Runtime.InteropServices;

namespace Genbox.FastGenetics.Engine;

/// <summary>The progress of a run after a generation.</summary>
[StructLayout(LayoutKind.Auto)]
public readonly record struct GenerationProgress
{
    /// <summary>Creates a progress value. The engine does this during a run. Create one yourself to test a custom <see cref="Abstracts.ITermination" />.</summary>
    /// <param name="generation">The number of completed generations.</param>
    /// <param name="bestFitness">The best fitness found so far, or null if there is none.</param>
    /// <param name="populationSize">The number of entities in the population.</param>
    /// <param name="evaluations">The number of entities scored.</param>
    /// <param name="cacheHits">The number of scores that were reused.</param>
    /// <param name="duration">The time since the run started.</param>
    /// <param name="stagnantGenerations">The number of generations since the best fitness improved.</param>
    /// <param name="goal">Whether a high or a low fitness is better.</param>
    /// <param name="distinctGenomes">The number of distinct genomes in the population, or null if they were not counted.</param>
    public GenerationProgress(int generation, double? bestFitness, int populationSize = 0, long evaluations = 0, long cacheHits = 0, TimeSpan duration = default, int stagnantGenerations = 0, OptimizationGoal goal = OptimizationGoal.Maximize, int? distinctGenomes = null)
    {
        Goal = goal;
        DistinctGenomes = distinctGenomes;
        Generation = generation;
        PopulationSize = populationSize;
        BestFitness = bestFitness;
        Evaluations = evaluations;
        CacheHits = cacheHits;
        Duration = duration;
        StagnantGenerations = stagnantGenerations;
    }

    /// <summary>Gets whether a high or a low fitness is better.</summary>
    public OptimizationGoal Goal { get; }

    /// <summary>Gets the number of distinct genomes in the population, or null if they were not counted. See <see cref="EvolutionOptions.TrackDiversity" />.</summary>
    public int? DistinctGenomes { get; }

    /// <summary>Gets the fraction of the population that is distinct. It is 1 when all genomes differ, and null if they were not counted.</summary>
    public double? Diversity => PopulationSize > 0 ? DistinctGenomes / (double)PopulationSize : null;

    /// <summary>Gets the number of entities scored so far, without those that reused a score.</summary>
    public long Evaluations { get; }

    /// <summary>Gets the number of entities that reused the score of an identical genome.</summary>
    public long CacheHits { get; }

    /// <summary>Gets the number of completed generations, including the initial population.</summary>
    public int Generation { get; }

    /// <summary>Gets the number of entities that survived the last completed generation.</summary>
    public int PopulationSize { get; }

    /// <summary>Gets the best fitness found so far, or null if no valid entity has been found.</summary>
    public double? BestFitness { get; }

    /// <summary>Gets the time since the run started.</summary>
    public TimeSpan Duration { get; }

    /// <summary>Gets the number of generations since the best fitness improved.</summary>
    public int StagnantGenerations { get; }
}