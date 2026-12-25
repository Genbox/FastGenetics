using System.Collections.Concurrent;
using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.CrossOver;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;
using Genbox.FastGenetics.Misc;
using Genbox.FastGenetics.Mutation;
using Genbox.FastGenetics.Reinsertion;
using Genbox.FastGenetics.Selection;
using Genbox.FastGenetics.Termination;
using Genbox.FastGenetics.Tests.Code;
using Microsoft.Extensions.Logging.Abstractions;

namespace Genbox.FastGenetics.Tests.Engine;

public sealed class GeneticEngineTests
{
    [Fact]
    public void Optimize_WhenGenesAreReused_KeepsBestCandidateIntact()
    {
        EvolutionOptions config = new EvolutionOptions { PopulationSize = 10, MaxReturned = 1, Termination = new MaxGenerationsTermination(10) };
        HashSet<IGene> genes = new HashSet<IGene>(ReferenceEqualityComparer.Instance);
        int evaluations = 0;
        Entity winner = Assert.Single(new GeneticEngine(config, [new IntGene("x", 0)], NullLogger.Instance).Optimize<int>([], (_, ref e) =>
        {
            IntGene gene = (IntGene)e.Genes[0];
            genes.Add(gene);
            gene.Value = ++evaluations;
            e.Fitness = -gene.Value;
        }, new DefaultRandom(42), TestContext.Current.CancellationToken).Candidates);

        Assert.Equal(100, evaluations);
        Assert.Equal(20, genes.Count);
        Assert.Equal(1, ((IntGene)winner.Genes[0]).Value);
        Assert.DoesNotContain(winner.Genes[0], genes);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(0.5, 1)]
    [InlineData(1, 2)]
    public void Optimize_WithCrossoverProbability_DrawsPerPairAndMutatesSkippedPairs(double probability, int crosses)
    {
        Queue<double> draws = new Queue<double>([0.2, 0.7]);
        DelegatedRandom random = new DelegatedRandom(static () => throw new InvalidOperationException(), draws.Dequeue);
        CountingCrossover crossover = new CountingCrossover();
        EvolutionOptions config = new EvolutionOptions
        {
            PopulationSize = 4,
            InitialPopulation = [[new BoolGene("b", false)], [new BoolGene("b", false)], [new BoolGene("b", false)], [new BoolGene("b", false)]],
            CrossoverProbability = probability,
            CrossOver = crossover,
            Mutation = new BitFlipMutation(1),
            Selection = new EliteSelection(1),
            Termination = new MaxGenerationsTermination(2)
        };

        GeneticEngine engine = new GeneticEngine(config, [new BoolGene("b", true)], NullLogger.Instance);
        int calls = 0;
        engine.Optimize<int>([], (_, ref e) =>
        {
            Assert.Equal(calls++ >= 4, ((BoolGene)e.Genes[0]).Value);
            e.Fitness = 1;
        }, random, TestContext.Current.CancellationToken);

        Assert.Equal(8, calls);
        Assert.Equal(crosses, crossover.Pairs);
        Assert.Equal(crosses == 1 ? 0 : 2, draws.Count);
    }

    [Fact]
    public void Optimize_WithCustomOperatorsAndRepair_KeepsBudget()
    {
        EvolutionOptions settings = new EvolutionOptions
        {
            PopulationSize = 8, MaxEvaluations = 82, Termination = new MaxGenerationsTermination(20),
            Selection = new RandomParents(),
            Mutation = new Increment(),
            Repair = static (row, _) =>
            {
                IntGene gene = (IntGene)row.Genes[1];
                gene.Value = Math.Min(5, gene.Value);
            },
            Reinsertion = new FitnessBasedReinsertion()
        };

        GeneticEngine<IntGene> engine = new GeneticEngine<IntGene>(settings, [new IntGene("x", 2, 0, 10), new IntGene("y", 1, 0, 10)]);
        OptimizationResult<Candidate<IntGene>> run = Run();
        Assert.Equal(82, run.Statistics.Evaluations);
        Assert.InRange(run.Statistics.BestFitness!.Value, 10, 14);

        Assert.Equal(run.Statistics.BestFitness, Run().Statistics.BestFitness);

        OptimizationResult<Candidate<IntGene>> Run() => engine.Optimize(static x => x[0].Value + x[1].Value, new XoshiroRandom(3), TestContext.Current.CancellationToken);
    }

    [Fact]
    public void Optimize_WithInitialPopulation_ClonesSeedsAndRejectsInvalidOnes()
    {
        EvolutionOptions config = new EvolutionOptions { PopulationSize = 4 };
        config.Termination = new MaxGenerationsTermination(1);
        config.InitialPopulation = [[new IntGene("x", 42)]];
        GeneticEngine engine = new GeneticEngine(config, [new IntGene("x", 0)], NullLogger.Instance);
        int calls = 0;
        engine.Optimize<int>([], (_, ref e) =>
        {
            if (calls++ == 0)
                Assert.Equal(42, ((IntGene)e.Genes[0]).Value);

            ((IntGene)e.Genes[0]).Value = 7;
        }, new DefaultRandom(42), TestContext.Current.CancellationToken);

        Assert.Equal(4, calls);
        Assert.Equal(42, ((IntGene)config.InitialPopulation[0][0]).Value);
        config.InitialPopulation = [[]];
        Assert.Throws<InvalidOperationException>(() => engine.Optimize<int>([], static (_, ref e) => e.Fitness = 0, new DefaultRandom(42), TestContext.Current.CancellationToken));
    }

    [Fact]
    public void Optimize_WithMaxDegreeOfParallelism_LimitsConcurrentEvaluations()
    {
        ConcurrentBag<int> levels = [];
        int active = 0;
        EvolutionOptions options = new EvolutionOptions { PopulationSize = 24, MaxDegreeOfParallelism = 2, Termination = new MaxGenerationsTermination(1) };
        new GeneticEngine(options, [new IntGene("x", 0)], NullLogger.Instance).Optimize<int>([], (_, ref entity) =>
        {
            levels.Add(Interlocked.Increment(ref active));
            Thread.SpinWait(20_000);
            Interlocked.Decrement(ref active);
            entity.Fitness = 0;
        }, new XoshiroRandom(1), TestContext.Current.CancellationToken);

        Assert.Equal(24, levels.Count);
        Assert.InRange(levels.Max(), 1, 2);
    }

    [Fact]
    public void Optimize_WithMinimizeGoal_RanksByCostAndStopsPastThreshold()
    {
        EvolutionOptions config = new EvolutionOptions
        {
            Goal = OptimizationGoal.Minimize,
            PopulationSize = 2,
            InitialPopulation = [[new IntGene("x", 3)], [new IntGene("x", 4)]],
            Selection = new EliteSelection(1),
            CrossoverProbability = 0,
            Mutation = new UniformMutation(1),
            Reinsertion = new FitnessBasedReinsertion(),
            Termination = new AnyTermination(new FitnessThresholdTermination(-1), new MaxGenerationsTermination(5))
        };

        GeneticEngine<IntGene> engine = new GeneticEngine<IntGene>(config, [new IntGene("x", 0)], NullLogger.Instance);
        OptimizationResult<Candidate<IntGene>> result = engine.Optimize(static genes => genes[0].Value, new ScriptedRandom([], [-2, 1]), TestContext.Current.CancellationToken);

        Assert.Equal(2, result.Statistics.Generation);
        Assert.Equal(-2, result.Statistics.BestFitness);
        Assert.Equal([-2, 1, 3, 4], result.Candidates.Select(static c => c.Fitness));
        Assert.Equal(TerminationReason.FitnessThreshold, result.TerminationReason);
    }

    [Fact]
    public void Optimize_WithPermutationOperators_PreservesMembershipAndTemplateGenes()
    {
        ICrossOver[] crossovers = [new CycleCrossOver(), new OrderCrossOver(), new PartiallyMappedCrossOver()];
        IMutation[] mutations = [new SwapMutation(1), new InversionMutation(1), new ScrambleMutation(1), new InsertionMutation(1)];

        for (ulong seed = 0; seed < 96; seed++)
        {
            XoshiroRandom random = new XoshiroRandom(seed);
            int size = random.Next(2, 65);
            EvolutionOptions options = new EvolutionOptions
            {
                PopulationSize = random.Next(2, 20),
                InitializeByShuffling = true,
                CrossOver = crossovers[seed % 3],
                Mutation = mutations[seed % 4],
                Termination = new MaxGenerationsTermination(4)
            };

            IntGene[] genes = Enumerable.Range(0, size).Select(i => new IntGene("city", i, 0, size)).ToArray();
            GeneticEngine<IntGene> engine = new GeneticEngine<IntGene>(options, genes, NullLogger.Instance);
            OptimizationResult<Candidate<IntGene>> result = engine.Optimize(genome =>
            {
                Assert.Equal(Enumerable.Range(0, size), genome.ToArray().Select(static g => g.Value).Order());
                return genome[0].Value;
            }, random, TestContext.Current.CancellationToken);

            foreach (Candidate<IntGene> candidate in result.Candidates)
                Assert.Equal(Enumerable.Range(0, size), candidate.Genes.Select(static g => g.Value).Order());

            Assert.Equal(Enumerable.Range(0, size), genes.Select(static g => g.Value));
        }
    }

    [Fact]
    public void Optimize_WithRepair_KeepsInactiveAndFrozenValues()
    {
        EvolutionOptions config = new EvolutionOptions
        {
            Repair = static (row, _) =>
            {
                ((CategoricalGene<string>)row.Genes[1]).Value = "a";
                if (!((BoolGene)row.Genes[0]).Value)
                    ((LogGene)row.Genes[2]).Value = 1;
            },
            Mutation = new UniformMutation(1),
            Termination = new MaxGenerationsTermination(5)
        };

        GeneticEngine engine = new GeneticEngine(config, [
            new BoolGene("active", false), new CategoricalGene<string>("type", "a", "a", "b"),
            new LogGene("rate", 1, 0.001, 10), new CategoricalGene<DayOfWeek>("day", DayOfWeek.Friday, Enum.GetValues<DayOfWeek>())
        ], NullLogger.Instance);

        engine.Optimize<int>([], static (_, ref e) =>
        {
            Assert.Equal("a", ((CategoricalGene<string>)e.Genes[1]).Value);
            double rate = ((LogGene)e.Genes[2]).Value;
            if (!((BoolGene)e.Genes[0]).Value)
                Assert.Equal(1, rate);

            Assert.InRange(rate, 0.001, 10);
            Assert.True(Enum.IsDefined(((CategoricalGene<DayOfWeek>)e.Genes[3]).Value));
            e.Fitness = rate;
        }, new XoshiroRandom(3), TestContext.Current.CancellationToken);
    }

    private sealed class CountingCrossover : ICrossOver
    {
        internal int Pairs { get; private set; }

        public void Cross(Entity left, Entity right, Entity first, Entity second, EvolutionContext context)
        {
            Pairs++;
            new OnePointCrossOver().Cross(left, right, first, second, context);
        }
    }

    private sealed class Increment : IMutation
    {
        public void Mutate(Entity entity, EvolutionContext context)
        {
            IntGene gene = (IntGene)entity.Genes[0];
            gene.Value = Math.Min(9, gene.Value + 1);
        }
    }

    private sealed class RandomParents : ISelection
    {
        public void Process(StaticArray<Entity> population, List<int> parents, int maxParents, EvolutionContext context)
        {
            for (int i = 0; i < maxParents; i++)
                parents.Add(context.Random.Next(population.Count));
        }
    }
}