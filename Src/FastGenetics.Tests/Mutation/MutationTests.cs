using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;
using Genbox.FastGenetics.Internals;
using Genbox.FastGenetics.Misc;
using Genbox.FastGenetics.Mutation;
using Genbox.FastGenetics.Selection;
using Genbox.FastGenetics.Termination;
using Genbox.FastGenetics.Tests.Code;
using Microsoft.Extensions.Logging.Abstractions;

namespace Genbox.FastGenetics.Tests.Mutation;

public sealed class MutationTests
{
    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(0)]
    public void Constructor_WithInvalidDeviation_Throws(double deviation) => Assert.Throws<ArgumentOutOfRangeException>(() => new GaussianMutation(1, deviation));

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(1.1)]
    [InlineData(-0.1)]
    public void Constructor_WithInvalidMutationRate_Throws(double rate)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new SwapMutation(rate));
        Assert.Throws<ArgumentOutOfRangeException>(() => new InversionMutation(rate));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GaussianMutation(rate, 1));
    }

    // A solver found these inputs. Each weight is finite, but their sum is not.
    [Fact]
    public void Constructor_WithOverflowingWeights_Throws()
    {
        UniformMutation mutation = new UniformMutation(1);
        Assert.Throws<ArgumentException>(() => new CompositeMutation((1.7976931348623153e+308, mutation), (5.4905099140227595e+292, mutation), (1.1125369292536007e-308, mutation)));
    }

    [Fact]
    public void Optimize_WithAdaptiveMutation_RaisesRateOnlyDuringStagnation()
    {
        EvolutionOptions config = new EvolutionOptions
        {
            PopulationSize = 2,
            InitialPopulation = [[new IntGene("x", 0)], [new IntGene("x", 0)]],
            Mutation = new AdaptiveMutation(0, 1, 1),
            CrossoverProbability = 0,
            Selection = new EliteSelection(1),
            Termination = new MaxGenerationsTermination(4)
        };

        GeneticEngine<IntGene> engine = new GeneticEngine<IntGene>(config, [new IntGene("x", 0)], NullLogger.Instance);
        OptimizationResult<Candidate<IntGene>> result = engine.Optimize(static genes => genes[0].Value, new ScriptedRandom([], [1, 2]), TestContext.Current.CancellationToken);
        Assert.Equal(2, result.Statistics.BestFitness);
        Assert.Equal(1, result.Statistics.StagnantGenerations);
    }

    [Fact]
    public void Process_WithFixedDraws_MutatesPredictedGenes()
    {
        // The first draw of each gene decides, and a draw equal to the rate leaves it alone.
        Assert.Equal([7, 2, 9], Mutate(new UniformMutation(0.5), Integers(), new ScriptedRandom([0.49, 0.5, 0], [7, 9])));
        Assert.Equal([4, 5, 6], Mutate(new UniformMutation(1), Integers(), new ScriptedRandom([], [4, 5, 6])));
        Assert.Equal([false, 5, false], Mutate(new BitFlipMutation(0.5), [new BoolGene("a", true), new IntGene("b", 5), new BoolGene("c", false)], new ScriptedRandom([0.1, 0.9], [])));

        // Box and Muller: sqrt(-2 ln(1/2)) cos(2 pi / 8) is 0.832554611, scaled by 2 and limited by the bounds.
        IGene[] reals = [new DoubleGene("a", 1, -10, 10), new IntGene("b", 5), new DoubleGene("c", 1, -10, 1.5), new DoubleGene("d", 1, -10, 10)];
        Assert.Equal([2.665109222, 5, 1.5, 1d], Mutate(new GaussianMutation(0.5, 2), reals, new ScriptedRandom([0, 0.5, 0.125, 0, 0.5, 0.125, 0.5], [])));

        // The middle of 10 and 1000 is 100. The real value of this gene is a logarithm.
        Assert.Equal([Math.Round(Math.Log(100), 9)], Mutate(new UniformMutation(1), [new LogGene("x", 20, 10, 1000)], new ScriptedRandom([0.5], [])));

        static IGene[] Integers() => [new IntGene("a", 1, 0, 10), new IntGene("b", 2, 0, 10), new IntGene("c", 3, 0, 10)];
    }

    [Fact]
    public void Process_WithOverflowingRange_ScalesPolynomialMutation()
    {
        // The width of the scaled range overflows, and the result must scale with it.
        const double scale = 1e308;

        foreach (double draw in new[] { 0, 0.2, 0.5, 0.7, 0.999 })
        {
            foreach (double value in new[] { -1.7, -0.5, 0, 1.2, 1.7 })
                Assert.True(Vectors.Near(Perturb(value, 1.7, draw), Perturb(value * scale, 1.7 * scale, draw) / scale, 1e-9));
        }

        static double Perturb(double value, double bound, double draw)
        {
            // An entity owns copies of its genes.
            StaticArray<Entity> population = new StaticArray<Entity>(1) { new Entity([new DoubleGene("x", value, -bound, bound)]) };
            new PolynomialMutation(1).Mutate(population[0], new EvolutionContext(new ScriptedRandom([draw], [])));
            return ((DoubleGene)population[0].Genes[0]).Value;
        }
    }

    [Fact]
    public void Process_WithPolynomialMutationAndEqualLogBounds_KeepsValueInBounds()
    {
        double min = 1e10;
        double max = Math.BitIncrement(min);
        StaticArray<Entity> population = new StaticArray<Entity>(1) { new Entity([new LogGene("x", min, min, max)]) };
        new PolynomialMutation(1).Mutate(population[0], new EvolutionContext(new XoshiroRandom(1)));
        Assert.InRange(((LogGene)population[0].Genes[0]).Value, min, max);
    }

    [Fact]
    public void Process_WithPolynomialMutationBelowMiddle_StaysBelowParent()
    {
        // A solver found these inputs, which round differently from the exact power.
        const double position = 0.49999999999999994;
        DoubleGene gene = new DoubleGene("x", position);
        StaticArray<Entity> population = new StaticArray<Entity>(1) { new Entity([gene]) };
        new PolynomialMutation(1, 1).Mutate(population[0], new EvolutionContext(new ScriptedRandom([0.1499998085200787], [])));
        Assert.InRange(((DoubleGene)population[0].Genes[0]).Value, 0, position);
    }

    [Fact]
    public void Process_WithPolynomialMutationOnLinearAndLogGenes_MatchesPymoo()
    {
        foreach (double[] row in Vectors.Load<Upstream>("upstream").Mutations)
        {
            (double low, double high, double x, double eta, double u, double expected) = (row[0], row[1], row[2], row[3], row[4], row[5]);

            // A logarithmic gene mutates like a linear gene over the logarithms.
            IGene[] genes = [new DoubleGene("x", x, low, high), new LogGene("y", Math.Clamp(Math.Exp(x), Math.Exp(low), Math.Exp(high)), Math.Exp(low), Math.Exp(high))];
            StaticArray<Entity> population = new StaticArray<Entity>(1) { new Entity(genes) };
            ScriptedRandom random = new ScriptedRandom([u, u], []);
            new PolynomialMutation(1, eta).Mutate(population[0], new EvolutionContext(random));
            Assert.True(random.Exhausted);
            Assert.Equal(expected, ((DoubleGene)population[0].Genes[0]).Value, 1e-9);
            Assert.Equal(expected, Math.Log(((LogGene)population[0].Genes[1]).Value), 1e-9);
        }
    }

    [Fact]
    public void Process_WithSequenceMutations_MatchesModel()
    {
        foreach (Mutation item in Vectors.Load<Model>("model").Mutations)
        {
            IMutation mutation = item.Method switch
            {
                "swap" => new SwapMutation(0.75),
                "inversion" => new InversionMutation(0.75),
                "insertion" => new InsertionMutation(0.75),
                _ => new ScrambleMutation(0.75)
            };

            StaticArray<Entity> population = new StaticArray<Entity>(1) { Genome(item.Genes) };
            ScriptedRandom random = new ScriptedRandom(item.Doubles, item.Ints);
            mutation.Mutate(population[0], new EvolutionContext(random));
            Assert.Equal(item.Expected, Values(population[0]));
            Assert.True(random.Exhausted);
        }
    }

    [Fact]
    public void Process_WithStagnationOrWeights_AppliesInterpolatedRate()
    {
        // Halfway through the window the rate is 0.4, and it stays at 0.6 afterwards.
        foreach ((int stagnant, double draw, bool mutates) in new[] { (0, 0.19, true), (0, 0.2, false), (2, 0.39, true), (2, 0.41, false), (4, 0.59, true), (9, 0.6, false) })
            Check(new AdaptiveMutation(0.2, 0.6, 4), new GenerationProgress(5, 1, stagnantGenerations: stagnant), draw, mutates);

        // Weights of 1 and 3 give the first operator a quarter of the draws.
        CompositeMutation composite = new CompositeMutation((1, new UniformMutation(1)), (3, new UniformMutation(0)));
        Assert.Equal([7], Mutate(composite, [new IntGene("x", 1, 0, 10)], new ScriptedRandom([0.249], [7])));
        Assert.Equal([1], Mutate(composite, [new IntGene("x", 1, 0, 10)], new ScriptedRandom([0.25], [])));

        static void Check(IMutation mutation, GenerationProgress progress, double draw, bool mutates) => Assert.Equal([mutates ? 7 : 1], Mutate(mutation, [new IntGene("x", 1, 0, 10)], new ScriptedRandom([draw], mutates ? [7] : []), progress));
    }

    private static Entity Genome(IEnumerable<int> values) => new Entity(values.Select(IGene (x) => new IntGene("x", x)).ToArray());

    private static int[] Values(Entity entity) => entity.Genes.Select(g => ((IntGene)g).Value).ToArray();

    private static IEnumerable<object> Mutate(IMutation mutation, IGene[] genes, ScriptedRandom random, GenerationProgress progress = default)
    {
        StaticArray<Entity> population = new StaticArray<Entity>(1) { new Entity(genes) };
        mutation.Mutate(population[0], new EvolutionContext(random) { Statistics = progress });
        Assert.True(random.Exhausted);
        return population[0].Genes.Select(g => g switch
        {
            IRealGene real => Math.Round(real.RealValue, 9),
            BoolGene bit => bit.Value,
            _ => (object)((IntGene)g).Value
        });
    }

    private sealed record Model(Mutation[] Mutations);
    private sealed record Mutation(string Method, int[] Genes, double[] Doubles, int[] Ints, int[] Expected);
    private sealed record Upstream(double[][] Mutations);
}