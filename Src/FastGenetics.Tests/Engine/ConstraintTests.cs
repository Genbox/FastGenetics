using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;
using Genbox.FastGenetics.Misc;
using Genbox.FastGenetics.Mutation;
using Genbox.FastGenetics.Selection;
using Genbox.FastGenetics.Termination;
using Genbox.FastGenetics.Tests.Code;
using Microsoft.Extensions.Logging.Abstractions;

namespace Genbox.FastGenetics.Tests.Engine;

public sealed class ConstraintTests
{
    [Fact]
    public void Optimize_WhenAllInfeasible_BreedsFromLowestViolations()
    {
        EvolutionOptions config = new EvolutionOptions
        {
            PopulationSize = 4,
            Initializer = static (i, _) => [new IntGene("x", i + 1)],
            Selection = new EliteSelection(0.5),
            ConstraintViolation = static e => Math.Abs((double)X(e)) + 1,
            CrossoverProbability = 0,
            Mutation = new UniformMutation(0),
            Termination = new MaxGenerationsTermination(2)
        };

        List<int> trace = new List<int>();
        OptimizationResult<Entity> result = Create(config).Optimize<int>([], (_, ref e) =>
        {
            trace.Add(X(e));
            e.Fitness = X(e);
        }, new DefaultRandom(5), TestContext.Current.CancellationToken);

        Assert.Equal([1, 2], trace.Skip(4).Take(2));
        Assert.Null(result.Statistics.BestFitness);
        Assert.Empty(result.Candidates);
    }

    [Fact]
    public void Optimize_WithConstraints_KeepsFitnessAndScoresByRank()
    {
        ScoreParents selection = new ScoreParents();
        EvolutionOptions config = new EvolutionOptions
        {
            PopulationSize = 4,
            Goal = OptimizationGoal.Minimize,
            Initializer = static (i, _) => [new IntGene("x", i + 1)],
            Selection = selection,
            ConstraintViolation = static e => X(e) == 1 ? 1 : 0,
            Termination = new MaxGenerationsTermination(2)
        };

        Create(config).Optimize<int>([], static (_, ref e) => e.Fitness = X(e), new DefaultRandom(5), TestContext.Current.CancellationToken);

        Assert.Equal([1, 2, 3, 4], selection.Fitness);
        Assert.Equal([2, 3, 4, 1], selection.BestFirst);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Optimize_WithInvalidConstraintViolation_Throws(double violation)
    {
        EvolutionOptions config = new EvolutionOptions { ConstraintViolation = _ => violation };
        Assert.Throws<InvalidOperationException>(() => Create(config).Optimize<int>([], static (_, ref e) => e.Fitness = 1, new DefaultRandom(2), TestContext.Current.CancellationToken));
    }

    [Fact]
    public void Optimize_WithRouletteWhenAllInfeasible_FavorsLowestViolation()
    {
        EvolutionOptions config = new EvolutionOptions
        {
            PopulationSize = 2,
            Initializer = static (i, _) => [new IntGene("x", i + 1)],
            Selection = new RouletteWheelSelection(),
            ConstraintViolation = static e => X(e),
            CrossoverProbability = 0,
            Mutation = new UniformMutation(0),
            Termination = new MaxGenerationsTermination(2)
        };

        List<int> trace = new List<int>();
        DelegatedRandom random = new DelegatedRandom(static () => 1, static () => 0.6);
        Create(config).Optimize<int>([], (_, ref e) =>
        {
            trace.Add(X(e));
            e.Fitness = X(e);
        }, random, TestContext.Current.CancellationToken);

        Assert.Equal([1, 2, 1, 1], trace);
    }

    private static int X(Entity entity) => ((IntGene)entity.Genes[0]).Value;

    private static GeneticEngine Create(EvolutionOptions config) => new GeneticEngine(config, [new IntGene("x", 0, 0, 11)], NullLogger.Instance);

    private sealed class ScoreParents : ISelection
    {
        internal List<int> BestFirst { get; } = [];
        internal List<double> Fitness { get; } = [];

        public void Process(StaticArray<Entity> population, List<int> parents, int maxParents, EvolutionContext context)
        {
            Fitness.AddRange(population.Select(static e => e.Fitness));
            BestFirst.AddRange(population.OrderByDescending(context.Score).Select(X));
            parents.AddRange([0, 1]);
        }
    }
}