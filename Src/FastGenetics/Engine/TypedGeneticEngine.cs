using Genbox.FastGenetics.Abstracts;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Genbox.FastGenetics.Engine;

/// <summary>Searches for genes with the best fitness by using a genetic algorithm. All genes have the same type. Use <see cref="GeneticEngine" /> to score with shared data or to set tags.</summary>
/// <typeparam name="TGene">The type of the genes.</typeparam>
public sealed class GeneticEngine<TGene> where TGene : class, IGene
{
    private readonly GeneticEngine _inner;

    /// <summary>Creates a genetic engine.</summary>
    /// <param name="config">The engine configuration.</param>
    /// <param name="genes">The genes of every entity. Must contain at least one gene, and no null.</param>
    /// <param name="logger">The logger for progress messages, or null to log nothing.</param>
    /// <exception cref="ArgumentNullException"><paramref name="config" /> or <paramref name="genes" /> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="genes" /> is empty or contains null.</exception>
    public GeneticEngine(EvolutionOptions config, TGene[] genes, ILogger? logger = null)
    {
        ArgumentNullException.ThrowIfNull(genes);

        TGene[] template = [.. genes];
        _inner = new GeneticEngine(config, logger ?? NullLogger.Instance, AsGenome(template));
    }

    /// <summary>Runs the search. The engine can be used again afterwards.</summary>
    /// <param name="objective">The function that computes the fitness of a genome.</param>
    /// <param name="random">The source of random numbers.</param>
    /// <param name="cancellationToken">The token that cancels the run.</param>
    /// <returns>The best solutions and statistics about the run.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="objective" /> or <paramref name="random" /> is null.</exception>
    /// <exception cref="InvalidOperationException">The configuration is not valid, an operator does not support the genes, or a callback or custom operator returned an invalid value.</exception>
    /// <exception cref="OperationCanceledException">The run was canceled.</exception>
    public OptimizationResult<Candidate<TGene>> Optimize(Objective<TGene> objective, IRandom random, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(objective);

        return ConvertResult(_inner.Optimize<int>([], (_, ref entity) => entity.Fitness = objective((TGene[])entity.Genes), random, cancellationToken));
    }

    private static OptimizationResult<Candidate<TGene>> ConvertResult(OptimizationResult<Entity> result) => result.Map(static e => new Candidate<TGene>((TGene[])e.Genes, e.Fitness, e.Generation));

    // ReSharper disable once CoVariantArrayConversion // The objective requires the original array type.
    private static IGene[] AsGenome(TGene[] genes) => genes;
}