using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Reinsertion;
using Genbox.FastGenetics.Termination;

namespace Genbox.FastGenetics.Engine;

/// <summary>The configuration of a genetic engine. It is checked when a run starts.</summary>
public sealed record EvolutionOptions
{
    /// <summary>Gets or sets whether a high or a low fitness is better. The default is <see cref="OptimizationGoal.Maximize" />.</summary>
    public OptimizationGoal Goal { get; set; }

    /// <summary>Gets or sets the number of entities in each generation. Must be at least 2. The default is 100.</summary>
    public int PopulationSize { get; set; } = 100;

    /// <summary>Gets or sets the largest number of solutions to return. They all have different genes. Must be at least 1. The default is 10.</summary>
    public int MaxReturned { get; set; } = 10;

    /// <summary>Gets or sets the number of threads that score entities. The default is 1. A value of 0 uses all processors when the population size is at least 256 and one thread otherwise, and -1 sets no limit.</summary>
    public int MaxDegreeOfParallelism { get; set; } = 1;

    /// <summary>Gets or sets a function to call after each completed generation.</summary>
    public Action<GenerationProgress>? GenerationCompleted { get; set; }

    /// <summary>Gets or sets the number of scores to remember, so that genomes seen before are not scored again. Must be greater than 0. The default is null, which turns the cache off. Only use it when the same genes always give the same fitness.</summary>
    public int? MaxCacheEntries { get; set; }

    /// <summary>Gets or sets the largest number of entities to score. Scores from the cache do not count. Must be at least 1. The default is no limit.</summary>
    public long MaxEvaluations { get; set; } = long.MaxValue;

    /// <summary>Gets or sets the condition that stops the run. The default is 100 generations.</summary>
    public ITermination Termination { get; set; } = new MaxGenerationsTermination(100);

    /// <summary>Gets or sets a function that corrects the genes of an entity before it is scored, for example to restore a legal combination of values.</summary>
    public Action<Entity, EvolutionContext>? Repair { get; set; }

    /// <summary>Gets or sets a function that creates the genes of the initial entities that <see cref="InitialPopulation" /> does not supply. It receives the index of the entity.</summary>
    public Func<int, EvolutionContext, IGene[]>? Initializer { get; set; }

    /// <summary>Gets or sets a function that measures how much a scored entity violates the constraints. It must return a finite number that is at least 0, where 0 means valid. Invalid entities rank after valid ones and are never returned as results.</summary>
    public Func<Entity, double>? ConstraintViolation { get; set; }

    /// <summary>Gets or sets whether to count the distinct genomes in each generation. See <see cref="GenerationProgress.Diversity" />.</summary>
    public bool TrackDiversity { get; set; }

    /// <summary>Gets or sets whether to replace entities that have the same genes as another entity. A duplicate can remain if no unused genes are found after a few attempts.</summary>
    public bool EliminateDuplicates { get; set; }

    /// <summary>Gets or sets the genes of the first entities. There can be at most <see cref="PopulationSize" /> of them, each with as many genes as the engine. The default is empty.</summary>
    public IGene[][] InitialPopulation { get; set; } = [];

    /// <summary>Gets or sets whether to shuffle the selected parents before they are paired.</summary>
    public bool ShuffleParents { get; set; }

    /// <summary>Gets or sets whether new entities are created by shuffling the genes of the engine instead of mutating them. Use it for permutations.</summary>
    public bool InitializeByShuffling { get; set; }

    /// <summary>Gets or sets the probability, from 0 to 1, that a pair of parents is combined. Otherwise, their children are copies. The default is 1.</summary>
    public double CrossoverProbability { get; set; } = 1;

    /// <summary>Gets or sets how parents are chosen. The default is null, which uses <see cref="Selection.TournamentSelection" /> with a size of 2.</summary>
    public ISelection? Selection { get; set; }

    /// <summary>Gets or sets how parents are combined. The default is null, which uses <see cref="CrossOver.OnePointCrossOver" />.</summary>
    public ICrossOver? CrossOver { get; set; }

    /// <summary>Gets or sets how children are mutated. The default is null, which uses <see cref="Mutation.UniformMutation" /> with a rate of 0.05.</summary>
    public IMutation? Mutation { get; set; }

    /// <summary>Gets or sets which entities survive to the next generation. The default is <see cref="PureReinsertion" />, which keeps only the children.</summary>
    public SurvivorSelection Reinsertion { get; set; } = new PureReinsertion();

    internal EvolutionOptions Snapshot(int length)
    {
        Validate(length);
        return this with { InitialPopulation = InitialPopulation.Select(static row => row.Select(static gene => gene.Clone()).ToArray()).ToArray() };
    }

    private void Validate(int length)
    {
        if (PopulationSize < 2 || MaxReturned < 1 || MaxEvaluations < 1 || MaxDegreeOfParallelism < -1 ||
            MaxCacheEntries <= 0 || Termination == null || Goal is not (OptimizationGoal.Minimize or OptimizationGoal.Maximize))
            throw new InvalidOperationException("Invalid population, limits, parallelism or stopping policy.");

        if (Reinsertion == null)
            throw new InvalidOperationException("Missing reinsertion policy.");

        if (CrossoverProbability is < 0 or > 1 or double.NaN)
            throw new InvalidOperationException("Crossover probability must be between zero and one.");

        if (InitialPopulation is not {} seeds || seeds.Length > PopulationSize ||
            seeds.Any(item => item is not {} row || row.Length != length || Array.IndexOf(row, null) >= 0))
            throw new InvalidOperationException("Initial candidates must fit the population and match the template length with no null genes.");
    }
}