using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;
using Genbox.FastGenetics.Misc;
using Genbox.FastGenetics.Mutation;
using Genbox.FastGenetics.Reinsertion;
using Genbox.FastGenetics.Termination;
using Microsoft.Extensions.Logging.Abstractions;

namespace Genbox.FastGenetics.Tests.Engine;

public sealed class OptimizationResultTests
{
    [Fact]
    public void Optimize_OverManyGenerations_KeepsDiscoveryGeneration()
    {
        Dictionary<int, int> discovered = [];
        int calls = 0;
        EvolutionOptions options = new EvolutionOptions
        {
            PopulationSize = 10, Termination = new MaxGenerationsTermination(8), Mutation = new UniformMutation(0.5)
        };

        GeneticEngine<IntGene> engine = new GeneticEngine<IntGene>(options, [new IntGene("x", 0, 0, 1000)], NullLogger.Instance);
        OptimizationResult<Candidate<IntGene>> result = engine.Optimize(genes =>
        {
            discovered.TryAdd(genes[0].Value, (calls++ / 10) + 1);
            return genes[0].Value;
        }, new XoshiroRandom(1), TestContext.Current.CancellationToken);

        Assert.Equal(result.Candidates.Select(c => discovered[c.Genes[0].Value]), result.Candidates.Select(static c => c.Generation));
    }

    [Theory]
    [InlineData(OptimizationGoal.Minimize)]
    [InlineData(OptimizationGoal.Maximize)]
    public void Optimize_WithBoundarySeed_KeepsBoundaryOptimum(OptimizationGoal goal)
    {
        // Neither bound has an exact binary form, so a rounded clamp would lose the optimum.
        (double Minimum, double Maximum) axis = (0.1, 0.3);
        double boundary = goal == OptimizationGoal.Minimize ? axis.Minimum : axis.Maximum;
        OptimizationResult<Candidate<double>> result = Run(goal, 34, 136, axis, Enumerable.Repeat(boundary, 5).ToArray(), static x => x.Sum(static v => v * v), mutation: 1);
        Candidate<double> best = Assert.Single(result.Candidates);
        Assert.Equal(136, result.Statistics.Evaluations);
        Assert.Equal(TerminationReason.EvaluationBudget, result.TerminationReason);
        Assert.All(best.Genes, x => Assert.InRange(x, axis.Minimum, axis.Maximum));
        Assert.Equal(5 * boundary * boundary, best.Fitness, 12);
    }

    [Fact]
    public void Optimize_WithCollidingGenomeHashes_ReturnsBestDistinctCandidates()
    {
        EvolutionOptions config = new EvolutionOptions
        {
            PopulationSize = 160,
            MaxReturned = 32,
            Initializer = static (i, _) => [new CollisionGene(i < 128 ? i : 255 - i)],
            Termination = new MaxGenerationsTermination(1)
        };

        GeneticEngine engine = new GeneticEngine(config, [new CollisionGene(0)], NullLogger.Instance);
        int score = 0;
        OptimizationResult<Entity> result = engine.Optimize<int>([], (_, ref e) => e.Fitness = score++, new DefaultRandom(42), TestContext.Current.CancellationToken);
        Assert.Equal(Enumerable.Range(128, 32).Reverse().Select(static i => (double)i), result.Candidates.Select(static e => e.Fitness));
        Assert.Equal(Enumerable.Range(96, 32), result.Candidates.Select(static e => ((CollisionGene)e.Genes[0]).Value));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Optimize_WithEvaluationLimit_KeepsPartialResults(int parallelism)
    {
        EvolutionOptions config = new EvolutionOptions { PopulationSize = 4 };
        config.MaxDegreeOfParallelism = parallelism;
        config.InitialPopulation = [[new IntGene("x", 1)], [new IntGene("x", 2)], [new IntGene("x", 3)], [new IntGene("x", 4)]];
        config.MaxEvaluations = 3;
        int calls = 0;
        int callbacks = 0;
        config.GenerationCompleted = _ => callbacks++;
        Entity[] results = new GeneticEngine(config, [new IntGene("x", 0)], NullLogger.Instance).Optimize([10], (data, ref e) =>
        {
            Interlocked.Increment(ref calls);
            e.Tag = ((IntGene)e.Genes[0]).Value;
            e.Fitness = data[0] * e.Tag;
        }, new DefaultRandom(42), TestContext.Current.CancellationToken).Candidates;

        Assert.Equal(3, calls);
        Assert.Equal(0, callbacks);
        Assert.Equal([30, 20, 10], results.Select(static e => e.Fitness));
        Assert.Equal([3, 2, 1], results.Select(static e => e.Tag));
    }

    [Theory]
    [InlineData(OptimizationGoal.Minimize)]
    [InlineData(OptimizationGoal.Maximize)]
    public void Optimize_WithNonFiniteScores_KeepsInfinityAndDropsNaN(OptimizationGoal goal)
    {
        foreach (double limit in new[] { 0.5, 1 })
        {
            double[] seed = [goal == OptimizationGoal.Minimize ? -limit : limit, 0];
            OptimizationResult<Candidate<double>> result = Run(goal, 16, 16, (-limit, limit), seed, static x => Math.Abs(x[0]) < 1 ? double.NaN : x[0] / 0d);
            Assert.Equal(16, result.Statistics.Evaluations);

            if (limit < 1)
            {
                Assert.Null(result.Statistics.BestFitness);
                Assert.Empty(result.Candidates);
            }
            else
            {
                Assert.Equal(goal == OptimizationGoal.Minimize ? double.NegativeInfinity : double.PositiveInfinity, result.Statistics.BestFitness);
                Assert.Equal(seed[0], Assert.Single(result.Candidates).Genes[0]);
            }
        }
    }

    [Fact]
    public void Optimize_WithRandomBudgetsAndCaching_ReturnsBestFirstAndCountsEvaluations()
    {
        for (ulong seed = 0; seed < 100; seed++)
        {
            XoshiroRandom random = new XoshiroRandom(seed);
            EvolutionOptions options = new EvolutionOptions
            {
                Goal = random.Next(2) == 0 ? OptimizationGoal.Minimize : OptimizationGoal.Maximize,
                PopulationSize = random.Next(2, 30),
                MaxEvaluations = random.Next(1, 150),
                MaxReturned = random.Next(1, 48),
                MaxCacheEntries = random.Next(2) == 0 ? null : random.Next(1, 30),
                Termination = new MaxGenerationsTermination(8)
            };

            GeneticEngine<IntGene> engine = new GeneticEngine<IntGene>(options, [new IntGene("x", 0, -10, 11)], NullLogger.Instance);
            int calls = 0;
            OptimizationResult<Candidate<IntGene>> result = engine.Optimize(genes =>
            {
                calls++;
                return genes[0].Value;
            }, random, TestContext.Current.CancellationToken);

            Assert.Equal(calls, result.Statistics.Evaluations);
            Assert.InRange(result.Statistics.Evaluations, 1, options.MaxEvaluations);
            Assert.InRange(result.Candidates.Length, 1, options.MaxReturned);
            double[] scores = result.Candidates.Select(static c => c.Fitness).ToArray();
            Assert.Equal(options.Goal == OptimizationGoal.Minimize ? scores.Distinct().Order() : scores.Distinct().OrderDescending(), scores);
            Assert.Equal(scores[0], result.Statistics.BestFitness);
            Assert.InRange((result.Statistics.Evaluations + result.Statistics.CacheHits) - ((long)result.Statistics.Generation * options.PopulationSize), 0, options.PopulationSize - 1);
        }
    }

    [Fact]
    public void Optimize_WithRepairedSurvivors_RecordsGenerationOfOwnScoring()
    {
        Dictionary<int, int> discovered = [];
        int next = 0;
        EvolutionOptions options = new EvolutionOptions
        {
            PopulationSize = 4, Termination = new MaxGenerationsTermination(6), Reinsertion = new EliteReinsertion(0.5),
            Repair = (entity, _) => ((IntGene)entity.Genes[0]).Value = ++next
        };

        int generation = 1;
        options.GenerationCompleted = _ => generation++;
        GeneticEngine<IntGene> engine = new GeneticEngine<IntGene>(options, [new IntGene("x", 0)], NullLogger.Instance);
        OptimizationResult<Candidate<IntGene>> result = engine.Optimize(genes =>
        {
            int value = genes[0].Value;
            discovered[value] = generation;
            return value;
        }, new XoshiroRandom(1), TestContext.Current.CancellationToken);

        Assert.Equal(result.Candidates.Select(e => discovered[e.Genes[0].Value]), result.Candidates.Select(static e => e.Generation));
    }

    [Theory]
    [InlineData(OptimizationGoal.Minimize)]
    [InlineData(OptimizationGoal.Maximize)]
    public void Optimize_WithSeededOptimum_ReturnsItWithinBudget(OptimizationGoal goal)
    {
        double[] seed = Enumerable.Repeat(goal == OptimizationGoal.Minimize ? 0d : 1d, 5).ToArray();
        List<GenerationProgress> seen = [];
        OptimizationResult<Candidate<double>> result = Run(goal, 16, 67, (-1, 1), seed, static x => x.Sum(static v => v * v), seen.Add);
        Assert.Equal(67, result.Statistics.Evaluations);
        Assert.Equal(TerminationReason.EvaluationBudget, result.TerminationReason);
        Assert.Equal(goal == OptimizationGoal.Minimize ? 0 : 5, result.Statistics.BestFitness);
        Assert.Equal(seed, Assert.Single(result.Candidates).Genes);

        // Callbacks describe completed generations. Three trailing evaluations still count.
        Assert.Equal(64, seen[^1].Evaluations);
        Assert.All(seen, p => Assert.Equal(goal, p.Goal));
    }

    private static OptimizationResult<Candidate<double>> Run(OptimizationGoal goal, int size, int budget, (double Minimum, double Maximum) axis, double[] seed, Func<double[], double> score, Action<GenerationProgress>? completed = null, double mutation = 0.1)
    {
        EvolutionOptions settings = new EvolutionOptions
        {
            Goal = goal, PopulationSize = size, MaxEvaluations = budget, MaxReturned = 1, InitialPopulation = [[.. Genes(seed)]],
            Mutation = new GaussianMutation(mutation, 0.15), GenerationCompleted = completed
        };

        return new GeneticEngine<DoubleGene>(settings, Genes(seed))
               .Optimize(genes => score(Values(genes)), new XoshiroRandom(17), TestContext.Current.CancellationToken)
               .Map(static c => new Candidate<double>(Values(c.Genes), c.Fitness));

        DoubleGene[] Genes(double[] row) => Array.ConvertAll(row, x => new DoubleGene("x", x, axis.Minimum, axis.Maximum));

        static double[] Values(ReadOnlySpan<DoubleGene> genes)
        {
            double[] row = new double[genes.Length];
            for (int i = 0; i < row.Length; i++)
                row[i] = genes[i].Value;

            return row;
        }
    }

    private sealed class CollisionGene(int value) : IGene
    {
        internal int Value { get; } = value;
        public string Name => "x";
        public IGene Clone() => new CollisionGene(Value);
        public void Mutate(IRandom rng) => throw new InvalidOperationException();
        public bool HasSameValue(IGene other) => other is CollisionGene gene && Value == gene.Value;
        public int GetValueHashCode() => 0;
    }
}