using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Internals.Helpers;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.Engine;

/// <summary>The state of a run, as seen by operators and callbacks. The engine creates it. Create one yourself to test an operator on its own.</summary>
/// <param name="random">The source of random numbers.</param>
/// <param name="populationSize">The configured population size.</param>
/// <param name="goal">Whether a high or a low fitness is better.</param>
/// <param name="cancellationToken">The token that cancels the run.</param>
/// <exception cref="ArgumentNullException"><paramref name="random" /> is null.</exception>
public sealed class EvolutionContext(IRandom random, int populationSize = 100, OptimizationGoal goal = OptimizationGoal.Maximize, CancellationToken cancellationToken = default)
{
    internal Entity? Leader { get; set; }
    internal IGene[]? Template { get; init; }
    internal bool ShuffleTemplate { get; init; }
    internal bool Ranked { get; init; }
    internal FitnessOrder Order { get; } = new FitnessOrder();

    /// <summary>Gets whether a high or a low fitness is better.</summary>
    public OptimizationGoal Goal { get; } = goal;

    /// <summary>Gets the source of random numbers. Operators must use it for a run to be repeatable.</summary>
    public IRandom Random { get; } = random ?? throw new ArgumentNullException(nameof(random));

    /// <summary>Gets the configured population size. The current population can be larger.</summary>
    public int PopulationSize { get; } = populationSize;

    /// <summary>Gets the token that cancels the run.</summary>
    public CancellationToken CancellationToken { get; } = cancellationToken;

    /// <summary>Gets the progress after the last completed generation. It is empty until the initial population is scored.</summary>
    public GenerationProgress Statistics { get; internal set; }

    /// <summary>Gets a score for comparing entities, where higher is always better. With constraints, it is a rank that places valid entities before invalid ones.</summary>
    /// <param name="entity">The scored entity.</param>
    /// <returns>The score, or NaN when the fitness is NaN.</returns>
    public double Score(Entity entity) => Ranked ? entity.Rank : Orient(entity.Fitness);

    // Turns a fitness into a number where higher is better.
    internal double Orient(double fitness) => Goal == OptimizationGoal.Minimize ? -fitness : fitness;

    internal Entity Create(Entity slot)
    {
        CancellationToken.ThrowIfCancellationRequested();
        Entity entity = Entity.CopyGenes(slot, Template ?? throw new InvalidOperationException("Creating a candidate requires the engine template."));
        if (ShuffleTemplate)
            GeneHelper.Shuffle(entity.Genes, Random);
        else
            entity.ForceMutate(Random);

        return entity;
    }
}