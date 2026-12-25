using System.Diagnostics;
using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.CrossOver;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Helpers;
using Genbox.FastGenetics.Mutation;
using Genbox.FastGenetics.Selection;
using Genbox.FastGenetics.Termination;
using Microsoft.Extensions.Logging;

namespace Genbox.FastGenetics.Internals.Run;

// Holds the state of a single run, so an engine can be used again.
internal sealed partial class EvolutionRun
{
    private readonly EvolutionOptions _config;
    private readonly EvolutionContext _context;
    private readonly ICrossOver _crossOver;
    private readonly PopulationDiversity _diversity;
    private readonly IGene[] _genes;
    private readonly ILogger _logger;
    private readonly IMutation _mutation;
    private readonly List<int> _parents;
    private readonly ISelection _selection;
    private readonly RunValidation _validation;

    internal EvolutionRun(EvolutionOptions config, IGene[] genes, ILogger logger, IRandom random, CancellationToken cancellationToken)
    {
        _config = config;
        _genes = genes;
        _logger = logger;
        _parents = new List<int>(config.PopulationSize);
        _selection = config.Selection ?? new TournamentSelection(2);
        _crossOver = config.CrossOver ?? new OnePointCrossOver();
        _mutation = config.Mutation ?? new UniformMutation(0.05);
        _context = new EvolutionContext(random, config.PopulationSize, config.Goal, cancellationToken)
        {
            Template = genes, ShuffleTemplate = config.InitializeByShuffling, Ranked = config.ConstraintViolation != null
        };

        _diversity = new PopulationDiversity(config, _context);
        _validation = new RunValidation(config, genes);
    }

    internal OptimizationResult<Entity> Run<T>(ReadOnlySpan<T> data, Simulation<T> simulation)
    {
        Stopwatch clock = Stopwatch.StartNew();
        CancellationToken cancellationToken = _context.CancellationToken;
        FitnessEvaluator<T> evaluator = new FitnessEvaluator<T>(_config, data, simulation, cancellationToken);
        CandidateRecorder recorder = new CandidateRecorder(_config.MaxReturned, _context, _config.ConstraintViolation, _logger);
        ScalarRanking? ranking = _context.Ranked ? new ScalarRanking(_context) : null;
        int capacity = checked(_config.PopulationSize * 2);
        _validation.Operators(_crossOver, _mutation);

        StaticArray<Entity> population = new StaticArray<Entity>(capacity);
        StaticArray<Entity> newPopulation = new StaticArray<Entity>(capacity);
        TerminationReason reason = TerminationReason.EvaluationBudget;
        int? distinct = null;
        int survivorCount = 0;
        int stagnant = 0;
        int generation = 0;

        Initialize(population);
        Complete(population);

        while (true)
        {
            LogGeneration(_logger, generation);
            evaluator.Evaluate(data, population);

            int scored = evaluator.Scored;
            bool improved = recorder.Record(population, scored, checked(generation + 1));

            cancellationToken.ThrowIfCancellationRequested();

            if (scored < population.Count)
                break;

            ranking?.Rank(population);

            if (generation > 0)
                _config.Reinsertion.Select(population, _context);

            survivorCount = population.Count;
            distinct = _diversity.CountDistinct(population);
            stagnant = improved || generation == 0 ? 0 : checked(stagnant + 1);
            generation = checked(generation + 1);
            _context.Leader = recorder.Leader;
            _context.Statistics = CurrentProgress();
            _config.GenerationCompleted?.Invoke(_context.Statistics);
            cancellationToken.ThrowIfCancellationRequested();
            if (evaluator.Evaluations >= _config.MaxEvaluations)
                break;

            if (_config.Termination.Process(_context.Statistics) is {} met)
            {
                reason = met;
                break;
            }

            Breed(population, newPopulation);
            Complete(newPopulation);
            population.TrimTo(0);
            (population, newPopulation) = (newPopulation, population);
        }

        GenerationProgress final = CurrentProgress();
        LogTermination(_logger, reason, final.Evaluations);
        string details = reason == TerminationReason.EvaluationBudget
            ? $"Evaluation budget reached ({final.Evaluations}/{_config.MaxEvaluations})"
            : _config.Termination.ToString() ?? reason.ToString();

        return new OptimizationResult<Entity>(recorder.Results(), final, reason, details);

        GenerationProgress CurrentProgress() => new GenerationProgress(generation, recorder.Leader?.Fitness, survivorCount, evaluator.Evaluations, evaluator.CacheHits, clock.Elapsed, stagnant, _context.Goal, distinct);
    }

    private void Initialize(StaticArray<Entity> population)
    {
        foreach (IGene[] genes in _config.InitialPopulation)
            population.Add(CreateEntity(genes));

        if (_config.Initializer != null)
        {
            while (population.Count < _config.PopulationSize)
            {
                _context.CancellationToken.ThrowIfCancellationRequested();
                if (_config.Initializer(population.Count, _context) is not {} row || row.Length != _genes.Length || Array.IndexOf(row, null) >= 0)
                    throw new InvalidOperationException("Initializer returned an invalid genome.");

                population.Add(CreateEntity(row));
            }
        }
        else if (population.Count == 0)
            population.Add(new Entity(_genes));
    }

    private Entity CreateEntity(IGene[] source)
    {
        // The typed engine casts the genes back to the array type of the template.
        Type type = _genes.GetType().GetElementType()!;
        if (!Array.TrueForAll(source, type.IsInstanceOfType))
            throw new ArgumentException("Every seed must match the genome type.", nameof(source));

        Entity entity = Entity.Prepare(default, _genes);
        for (int i = 0; i < source.Length; i++)
            entity.SetGene(i, source[i]);

        return entity;
    }

    private void Breed(StaticArray<Entity> population, StaticArray<Entity> children)
    {
        _parents.Clear();
        _selection.Process(population, _parents, _config.PopulationSize, _context);
        RunValidation.Parents(_parents, population.Count, _config.PopulationSize);
        if (_parents.Count % 2 != 0)
            _parents.RemoveAt(_parents.Count - 1);

        if (_config.ShuffleParents)
            GeneHelper.Shuffle(_parents, _context.Random);

        for (int i = 0; i < _parents.Count; i += 2)
            Cross(population[_parents[i]], population[_parents[i + 1]], children);

        for (int i = 0; i < children.Count; i++)
            _mutation.Mutate(children[i], _context);

        _config.Reinsertion.Prepare(population, children, _context);
    }

    private void Cross(Entity left, Entity right, StaticArray<Entity> children)
    {
        double probability = _config.CrossoverProbability;

        if (probability >= 1 || (probability > 0 && _context.Random.NextDouble() < probability))
        {
            Entity first = Entity.Prepare(children.NextSlot(0), left.Genes);
            Entity second = Entity.Prepare(children.NextSlot(1), right.Genes);
            _crossOver.Cross(left, right, first, second, _context);
            children.Add(first);
            children.Add(second);
        }
        else
        {
            children.Add(Entity.CopyGenes(children.NextSlot(0), left.Genes));
            children.Add(Entity.CopyGenes(children.NextSlot(0), right.Genes));
        }
    }

    // Fills up, repairs and checks the population before it is scored.
    private void Complete(StaticArray<Entity> population)
    {
        _diversity.Fill(population);

        if (_config.Repair != null)
        {
            for (int i = 0; i < population.Count; i++)
            {
                _config.Repair(population[i], _context);
                population[i].Generation = 0;
            }
        }

        _diversity.ReplaceDuplicates(population);
        _validation.Population(population);
    }

    [LoggerMessage(LogLevel.Debug, "Run completed with {Reason} after {Evaluations} evaluations")]
    private static partial void LogTermination(ILogger logger, TerminationReason reason, long evaluations);

    [LoggerMessage(LogLevel.Trace, "Generation: {Generation}")]
    private static partial void LogGeneration(ILogger logger, int generation);
}