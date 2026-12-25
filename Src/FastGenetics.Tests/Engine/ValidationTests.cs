using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.CrossOver;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;
using Genbox.FastGenetics.Misc;
using Genbox.FastGenetics.Mutation;
using Genbox.FastGenetics.Termination;
using Microsoft.Extensions.Logging.Abstractions;

namespace Genbox.FastGenetics.Tests.Engine;

public sealed class ValidationTests
{
    [Fact]
    public void Constructor_WithInvalidArguments_Throws()
    {
        EvolutionOptions config = new EvolutionOptions();
        IntGene gene = new IntGene("A", 0, 0, 1);

        Assert.Throws<ArgumentNullException>("config", () => new GeneticEngine(null!, [gene], NullLogger.Instance));
        Assert.Throws<ArgumentNullException>("genes", () => new GeneticEngine(config, null!, NullLogger.Instance));
        Assert.Throws<ArgumentNullException>("logger", () => new GeneticEngine(config, [gene], null!));
        Assert.Throws<ArgumentException>("genes", () => new GeneticEngine(config, [], NullLogger.Instance));
        Assert.Throws<ArgumentException>("genes", () => new GeneticEngine(config, [gene, null!], NullLogger.Instance));
    }

    [Fact]
    public void Optimize_WithBrokenPermutation_Throws()
    {
        EvolutionOptions config = new EvolutionOptions { InitializeByShuffling = true, CrossOver = new OrderCrossOver(), Mutation = new CompositeMutation((1, new UniformMutation(0.1))) };
        Check(nameof(UniformMutation));

        config.Mutation = new SwapMutation(0.1);
        config.Repair = static (row, _) => ((IntGene)row.Genes[0]).Value = ((IntGene)row.Genes[1]).Value;
        Check("Invalid permutation in population");

        void Check(string message)
        {
            InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => Create(config).Optimize(static _ => 1, new DefaultRandom(1), TestContext.Current.CancellationToken));
            Assert.Contains(message, ex.Message, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Optimize_WithIncompatibleInitialPopulation_Throws()
    {
        EvolutionOptions config = new EvolutionOptions { InitialPopulation = [[new BoolGene("b", true)]] };
        GeneticEngine<IntGene> engine = new GeneticEngine<IntGene>(config, [new IntGene("x", 0)], NullLogger.Instance);
        Assert.Throws<ArgumentException>(() => engine.Optimize(static _ => 1, new DefaultRandom(42), TestContext.Current.CancellationToken));
    }

    [Fact]
    public void Optimize_WithIncompatibleOperators_Throws()
    {
        EvolutionOptions config = new EvolutionOptions
        {
            Mutation = new CompositeMutation((1, new BitFlipMutation(0.5)))
        };

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => Create(config).Optimize(static _ => 1, new DefaultRandom(1), TestContext.Current.CancellationToken));
        Assert.Contains(nameof(BitFlipMutation), ex.Message, StringComparison.Ordinal);

        config.Mutation = null;
        config.CrossOver = new ArithmeticCrossOver();
        Assert.Throws<InvalidOperationException>(() => Create(config).Optimize(static _ => 1, new DefaultRandom(1), TestContext.Current.CancellationToken));

        // A permutation search looks inside a composite for mutations that change values.
        config.CrossOver = new OrderCrossOver();
        config.Mutation = new CompositeMutation((1, new SwapMutation(0.5)), (1, new UniformMutation(0.5)));
        ex = Assert.Throws<InvalidOperationException>(() => Create(config).Optimize(static _ => 1, new DefaultRandom(1), TestContext.Current.CancellationToken));
        Assert.Contains(nameof(UniformMutation), ex.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(-1, 1, 1, 1)]
    [InlineData(1.1, 1, 1, 1)]
    [InlineData(double.NaN, 1, 1, 1)]
    [InlineData(1, 0, 1, 1)]
    [InlineData(1, 1, 0, 1)]
    [InlineData(1, 1, 1, -2)]
    public void Optimize_WithInvalidOption_Throws(double probability, int evaluations, int maxReturned, int parallelism)
    {
        EvolutionOptions config = new EvolutionOptions { CrossoverProbability = probability, MaxEvaluations = evaluations, MaxReturned = maxReturned, MaxDegreeOfParallelism = parallelism };
        Assert.Throws<InvalidOperationException>(() => Create(config).Optimize(static _ => 1, new DefaultRandom(42), TestContext.Current.CancellationToken));
    }

    [Fact]
    public void Optimize_WithInvalidParentIndex_Throws()
    {
        EvolutionOptions options = new EvolutionOptions { PopulationSize = 4, Termination = new MaxGenerationsTermination(2), Selection = new InvalidParents() };
        Assert.Throws<InvalidOperationException>(() => Create(options).Optimize(static _ => 1, new XoshiroRandom(12), TestContext.Current.CancellationToken));
    }

    [Fact]
    public void Optimize_WithMissingGene_Throws()
    {
        EvolutionOptions config = new EvolutionOptions { Repair = static (row, _) => row.Genes[1] = null! };
        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => Create(config).Optimize(static _ => 1, new DefaultRandom(1), TestContext.Current.CancellationToken));
        Assert.Contains("Invalid genome", ex.Message, StringComparison.Ordinal);
    }

    private static GeneticEngine<IntGene> Create(EvolutionOptions options) => new GeneticEngine<IntGene>(options, [new IntGene("x", 0, -50, 51), new IntGene("y", 1, -50, 51)], NullLogger.Instance);

    private sealed class InvalidParents : ISelection
    {
        public void Process(StaticArray<Entity> population, List<int> parents, int maxParents, EvolutionContext context)
        {
            for (int i = 0; i < maxParents; i++)
                parents.Add(population.Count);
        }
    }
}