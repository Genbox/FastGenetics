using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;
using Genbox.FastGenetics.Misc;
using Genbox.FastGenetics.Selection;
using Genbox.FastGenetics.Tests.Code;
using static Genbox.FastGenetics.Engine.OptimizationGoal;

namespace Genbox.FastGenetics.Tests.Selection;

public sealed class SelectionTests
{
    [Fact]
    public void Constructor_WithTournamentSizeBelowOne_Throws() => Assert.Throws<ArgumentOutOfRangeException>("tournamentSize", () => new TournamentSelection(0));

    [Fact]
    public void Process_WithBoltzmannWhenAllNegativeInfinity_SelectsEveryEntity()
    {
        StaticArray<Entity> population = new StaticArray<Entity>(3)
        {
            new Entity([]) { Fitness = double.NegativeInfinity },
            new Entity([]) { Fitness = double.NegativeInfinity },
            new Entity([]) { Fitness = double.NegativeInfinity }
        };

        List<int> parents = new List<int>();
        new BoltzmannSelection(1).Process(population, parents, 200, new EvolutionContext(new DefaultRandom(42)));

        Assert.Contains(0, parents);
        Assert.Contains(1, parents);
        Assert.Contains(2, parents);
    }

    [Fact]
    public void Process_WithEachSelection_MatchesModel()
    {
        foreach (Choice item in Vectors.Load<Model>("model").Selections)
        {
            ISelection selection = item.Method switch
            {
                "roulette" => new RouletteWheelSelection(),
                "rank" => new RankSelection(),
                "tournament1" => new TournamentSelection(1),
                "tournament3" => new TournamentSelection(3),
                "universal" => new StochasticUniversalSamplingSelection(),
                "elite" => new EliteSelection(0.5),
                _ => new BoltzmannSelection(2)
            };

            double[] fitness = item.Fitness;
            StaticArray<Entity> population = new StaticArray<Entity>(fitness.Length);
            foreach (double value in fitness)
                population.Add(new Entity([]) { Fitness = value });

            OptimizationGoal goal = item.Minimize ? Minimize : Maximize;
            ScriptedRandom random = new ScriptedRandom(item.Doubles, item.Ints);
            List<int> parents = [];
            selection.Process(population, parents, 6, new EvolutionContext(random, goal: goal));
            Assert.Equal(item.Expected, parents);
            Assert.True(random.Exhausted);
        }
    }

    [Theory]
    [InlineData(Minimize)]
    [InlineData(Maximize)]
    public void Process_WithEliteTiesAndSpecialScores_MatchesStableSort(OptimizationGoal goal)
    {
        XoshiroRandom random = new XoshiroRandom(63);
        double[] scores = [double.NaN, 0, -0.0, double.NegativeInfinity, double.PositiveInfinity, double.Epsilon, -5, 1];

        // One context sorts every population, in sizes that grow and shrink its reused buffer.
        EvolutionContext context = new EvolutionContext(random, goal: goal);
        EliteSelection selection = new EliteSelection(1);

        foreach (int count in new[] { 99, 2, 15, 16, 17, 18, 257, 31, 32, 33 })
        {
            StaticArray<Entity> rows = new StaticArray<Entity>(count);
            for (int i = 0; i < count; i++)
                rows.Add(new Entity([new IntGene("id", i)]) { Fitness = scores[random.Next(scores.Length)] });

            int[] sorted = Enumerable.Range(0, count).OrderBy(i => double.IsNaN(rows[i].Fitness))
                                     .ThenBy(i => goal == Minimize ? rows[i].Fitness : -rows[i].Fitness).ToArray();

            for (int take = 1; take <= count; take++)
            {
                List<int> picked = new List<int>();
                selection.Process(rows, picked, take, context);
                Assert.Equal(sorted.Take(take), picked);
            }
        }
    }

    [Fact]
    public void Process_WithRouletteAfterResize_RebuildsScaledWeights()
    {
        RouletteWheelSelection selector = new RouletteWheelSelection();
        StaticArray<Entity> population = new StaticArray<Entity>(5);
        List<int> parents = new List<int>();

        static DelegatedRandom Stratified()
        {
            int step = 0;
            return new DelegatedRandom(static () => 1, () => (step++ + 0.5) / 1000);
        }

        foreach (double value in new[] { double.NaN, 1, 3, 0, -1 })
            population.Add(new Entity([]) { Fitness = value });

        selector.Process(population, parents, 1000, new EvolutionContext(Stratified()));
        Assert.Equal(250, parents.Count(static i => i == 1));
        Assert.Equal(750, parents.Count(static i => i == 2));
        population.TrimTo(3);
        parents.Clear();
        selector.Process(population, parents, 1000, new EvolutionContext(Stratified(), goal: Minimize));
        Assert.All(parents, static i => Assert.Equal(1, i));
        population[1].Fitness = double.PositiveInfinity;
        parents.Clear();
        selector.Process(population, parents, 10, new EvolutionContext(MaxRandom.Instance));
        Assert.All(parents, static i => Assert.Equal(1, i));
    }

    [Fact]
    public void Process_WithTournamentAndNaN_SelectsNumericFitness()
    {
        StaticArray<Entity> population = new StaticArray<Entity>(2)
        {
            new Entity([]) { Fitness = double.NaN },
            new Entity([]) { Fitness = double.NegativeInfinity }
        };

        TournamentSelection selection = new TournamentSelection(2);
        List<int> parents = [];

        selection.Process(population, parents, 2, new EvolutionContext(new ScriptedRandom([], [0, 1, 1, 0])));

        Assert.Equal([1, 1], parents);
    }

    [Theory]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.MaxValue)]
    public void Process_WithUniversalOverflowingSum_SelectsLargestFitness(double fitness)
    {
        StaticArray<Entity> population = new StaticArray<Entity>(3)
        {
            new Entity([]) { Fitness = 1 },
            new Entity([]) { Fitness = fitness },
            new Entity([]) { Fitness = double.IsPositiveInfinity(fitness) ? 1 : fitness }
        };

        List<int> parents = new List<int>();
        new StochasticUniversalSamplingSelection().Process(population, parents, 3, new EvolutionContext(new DelegatedRandom(() => 0, () => 0.5)));

        Assert.Equal(3, parents.Count);
        Assert.All(parents, x => Assert.InRange(x, 1, 2));

        if (double.IsPositiveInfinity(fitness))
            Assert.All(parents, x => Assert.Equal(1, x));
    }

    [Fact]
    public void Process_WithUniversalPointerNearTotal_SkipsWeightlessEntity()
    {
        StaticArray<Entity> population = new StaticArray<Entity>(2) { new Entity([]) { Fitness = 1 }, new Entity([]) { Fitness = double.NaN } };

        for (int count = 1; count <= 64; count++)
        {
            List<int> parents = [];
            DelegatedRandom random = new DelegatedRandom(static () => 0, static () => Math.BitDecrement(1.0));
            new StochasticUniversalSamplingSelection().Process(population, parents, count, new EvolutionContext(random));
            Assert.Equal(Enumerable.Repeat(0, count), parents);
        }
    }

    private sealed record Choice(string Method, double[] Fitness, bool Minimize, double[] Doubles, int[] Ints, int[] Expected);
    private sealed record Model(Choice[] Selections);
}