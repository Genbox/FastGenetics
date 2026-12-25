using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;
using Genbox.FastGenetics.Misc;
using Genbox.FastGenetics.Mutation;
using Genbox.FastGenetics.Reinsertion;
using Genbox.FastGenetics.Selection;
using Genbox.FastGenetics.Termination;
using Microsoft.Extensions.Logging.Abstractions;

namespace Genbox.FastGenetics.Tests.Engine;

public sealed class FitnessCacheTests
{
    [Theory]
    [InlineData(null, 12)]
    [InlineData(32, 2)]
    public void Optimize_WhenRunTwiceWithCaching_RestartsCacheAndCounts(int? caching, int expected)
    {
        EvolutionOptions config = Options();
        config.MaxCacheEntries = caching;
        config.Reinsertion = new EliteReinsertion(1, true);
        GeneticEngine engine = Create(config);

        for (int run = 1; run <= 2; run++)
        {
            int calls = 0;
            long total = 0;
            config.GenerationCompleted = progress => total = progress.Evaluations;
            Entity[] best = engine.Optimize([run], (data, ref e) =>
            {
                calls++;
                e.Tag = data[0];
                e.Fitness = Value(e) + e.Tag;
            }, new DefaultRandom(42), TestContext.Current.CancellationToken).Candidates;

            Assert.Equal(expected, calls);
            Assert.Equal(expected, total);
            Assert.Equal(2, best.Length);
            Assert.Equal(run, best[0].Tag);
            Assert.Equal(2 + run, best[0].Fitness);
        }
    }

    [Fact]
    public void Optimize_WithBoundedCache_EvictsInFifoOrder()
    {
        EvolutionOptions config = new EvolutionOptions
        {
            PopulationSize = 4,
            MaxCacheEntries = 2,
            Initializer = static (i, _) => [new IntGene("x", i)],
            CrossoverProbability = 0,
            Selection = new EliteSelection(1),
            Mutation = new UniformMutation(0),
            Termination = new MaxGenerationsTermination(4)
        };

        GeneticEngine<IntGene> engine = new GeneticEngine<IntGene>(config, [new IntGene("x", 0)], NullLogger.Instance);
        List<int> trace = new List<int>();

        double Evaluate(ReadOnlySpan<IntGene> genes)
        {
            trace.Add(genes[0].Value);
            return -genes[0].Value;
        }

        CancellationToken token = TestContext.Current.CancellationToken;
        OptimizationResult<Candidate<IntGene>> result = engine.Optimize(Evaluate, new XoshiroRandom(12), token);
        Assert.Equal([0, 1, 2, 3, 0, 1, 2, 3, 0, 1], trace);
        Assert.Equal(6, result.Statistics.CacheHits);
    }

    [Fact]
    public void Optimize_WithDistinctCaching_RestoresDuplicatesBeforeSelection()
    {
        EvolutionOptions config = Options();
        config.MaxCacheEntries = 128;
        config.Selection = new VerifyScores();
        config.CrossoverProbability = 0;
        config.Mutation = new UniformMutation(0);
        int calls = 0;
        Create(config).Optimize<int>([], (_, ref e) =>
        {
            calls++;
            e.Tag = Value(e) + 10;
            e.Fitness = e.Tag;
        }, new DefaultRandom(42), TestContext.Current.CancellationToken);

        Assert.Equal(2, calls);
    }

    [Fact]
    public void Optimize_WithParallelismAndCaching_EvaluatesEachGenomeOnce()
    {
        EvolutionOptions config = new EvolutionOptions
        {
            PopulationSize = 6,
            MaxDegreeOfParallelism = 2,
            MaxCacheEntries = 128,
            Initializer = static (i, _) => [new IntGene("x", i % 3)],
            Mutation = new UniformMutation(0),
            Termination = new MaxGenerationsTermination(3)
        };

        int calls = 0;
        OptimizationResult<Entity> result = Create(config).Optimize([10], (data, ref e) =>
        {
            Interlocked.Increment(ref calls);
            e.Fitness = Value(e) + data[0];
        }, new DefaultRandom(4), TestContext.Current.CancellationToken);

        Assert.Equal(12, result.Statistics.BestFitness);
        Assert.Equal(3, calls);
        Assert.Equal(15, result.Statistics.CacheHits);
    }

    [Fact]
    public void Optimize_WithPendingDuplicatesAtFullBudget_CountsCacheHits()
    {
        EvolutionOptions options = new EvolutionOptions
        {
            Goal = OptimizationGoal.Minimize, PopulationSize = 5, MaxEvaluations = 2, MaxCacheEntries = 1,
            Initializer = static (i, _) => [new IntGene("x", i == 4 ? 0 : 2 - (i % 2))]
        };

        GeneticEngine<IntGene> engine = new GeneticEngine<IntGene>(options, [new IntGene("x", 0)]);
        OptimizationResult<Candidate<IntGene>> result = engine.Optimize(static row => row[0].Value, new XoshiroRandom(7), TestContext.Current.CancellationToken);
        Assert.Equal(2, result.Statistics.Evaluations);
        Assert.Equal(2, result.Statistics.CacheHits);
        Assert.Equal(1, result.Statistics.BestFitness);
        Assert.Equal(0, result.Statistics.Generation);
    }

    private static EvolutionOptions Options() => new EvolutionOptions
    {
        PopulationSize = 4,
        InitialPopulation = [[new IntGene("x", 1)], [new IntGene("x", 2)], [new IntGene("x", 1)], [new IntGene("x", 2)]],
        Termination = new MaxGenerationsTermination(3)
    };

    private static GeneticEngine Create(EvolutionOptions options) => new GeneticEngine(options, [new IntGene("x", 0)], NullLogger.Instance);

    private static int Value(Entity entity) => ((IntGene)entity.Genes[0]).Value;

    private sealed class VerifyScores : ISelection
    {
        public void Process(StaticArray<Entity> population, List<int> parents, int maxParents, EvolutionContext context)
        {
            for (int i = 0; i < population.Count; i++)
            {
                Assert.Equal(Value(population[i]) + 10, population[i].Tag);
                Assert.Equal(population[i].Tag, population[i].Fitness);
                parents.Add(i);
            }
        }
    }
}