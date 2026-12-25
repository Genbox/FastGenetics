using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Internals.Run;
using Microsoft.Extensions.Logging;

namespace Genbox.FastGenetics.Engine;

/// <summary>Searches for genes with the best fitness by using a genetic algorithm. It accepts genes of different types and can score them with shared data. Use <see cref="GeneticEngine{TGene}" /> when all genes have the same type.</summary>
public sealed class GeneticEngine
{
    private readonly EvolutionOptions _config;
    private readonly IGene[] _genes;
    private readonly ILogger _logger;

    /// <summary>Creates a genetic engine.</summary>
    /// <param name="config">The engine configuration.</param>
    /// <param name="genes">The genes of every entity. Must contain at least one gene, and no null.</param>
    /// <param name="logger">The logger for progress messages.</param>
    /// <exception cref="ArgumentNullException"><paramref name="config" />, <paramref name="genes" /> or <paramref name="logger" /> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="genes" /> is empty or contains null.</exception>
    public GeneticEngine(EvolutionOptions config, IGene[] genes, ILogger logger) : this(config, logger, [.. genes ?? throw new ArgumentNullException(nameof(genes))]) {}

    // Every genome of a run gets the array type of the template.
    internal GeneticEngine(EvolutionOptions config, ILogger logger, IGene[] genes)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(logger);

        if (genes.Length == 0)
            throw new ArgumentException("Must contain at least one gene.", nameof(genes));

        if (Array.IndexOf(genes, null) >= 0)
            throw new ArgumentException("Must not contain null.", nameof(genes));

        _config = config;
        _genes = genes;
        _logger = logger;
    }

    /// <summary>Runs the search. The engine can be used again afterwards.</summary>
    /// <typeparam name="T">The type of the shared data.</typeparam>
    /// <param name="data">The data to pass to <paramref name="simulation" />.</param>
    /// <param name="simulation">The function that scores an entity.</param>
    /// <param name="random">The source of random numbers.</param>
    /// <param name="cancellationToken">The token that cancels the run.</param>
    /// <returns>The best entities and statistics about the run.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="simulation" /> or <paramref name="random" /> is null.</exception>
    /// <exception cref="InvalidOperationException">The configuration is not valid, an operator does not support the genes, or a callback or custom operator returned an invalid value.</exception>
    /// <exception cref="OperationCanceledException">The run was canceled.</exception>
    public OptimizationResult<Entity> Optimize<T>(ReadOnlySpan<T> data, Simulation<T> simulation, IRandom random, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(simulation);
        ArgumentNullException.ThrowIfNull(random);

        cancellationToken.ThrowIfCancellationRequested();
        EvolutionOptions config = _config.Snapshot(_genes.Length);
        return new EvolutionRun(config, new Entity(_genes).Genes, _logger, random, cancellationToken).Run(data, simulation);
    }
}