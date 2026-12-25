using Genbox.FastGenetics.CrossOver;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;
using Genbox.FastGenetics.Misc;
using Genbox.FastGenetics.Mutation;
using Genbox.FastGenetics.Reinsertion;
using Genbox.FastGenetics.Selection;
using Genbox.FastGenetics.Termination;
using Microsoft.Extensions.Logging.Abstractions;

namespace Genbox.FastGenetics.Tests.Engine;

// Runs whole searches a second time with plain loops that follow the documented rules and the same random draws.
public sealed class SimulationTests
{
    [Theory]
    [InlineData(false, OptimizationGoal.Maximize, 42)]
    [InlineData(true, OptimizationGoal.Maximize, 42)]
    [InlineData(false, OptimizationGoal.Minimize, 7)]
    [InlineData(true, OptimizationGoal.Minimize, 8)]
    public void Optimize_WithObjectGenes_MatchesSimulation(bool twoPoints, OptimizationGoal goal, int seed)
    {
        const int n = 17, elites = 3, generations = 12;
        List<int> actual = [];
        EvolutionOptions options = new EvolutionOptions
        {
            PopulationSize = n, ShuffleParents = true, Goal = goal, Selection = new TournamentSelection(3), Mutation = new UniformMutation(0.1), Reinsertion = new EliteReinsertion(0.2),
            CrossOver = twoPoints ? new TwoPointCrossOver() : new OnePointCrossOver(), Termination = new MaxGenerationsTermination(generations)
        };

        DefaultRandom engineRandom = new DefaultRandom(seed);
        GeneticEngine engine = new GeneticEngine(options, [new IntGene("x", 50, 0, 100), new IntGene("y", 50, 0, 100), new IntGene("z", 50, 0, 100)], NullLogger.Instance);
        engine.Optimize<int>([], (_, ref entity) =>
        {
            int score = entity.Genes.Aggregate(0, static (sum, gene) => (sum * 100) + ((IntGene)gene).Value);
            actual.Add(score);
            entity.Fitness = score;
        }, engineRandom, TestContext.Current.CancellationToken);

        DefaultRandom random = new DefaultRandom(seed);
        List<int> expected = [];
        List<int[]> population = [[50, 50, 50]];
        while (population.Count < n)
            population.Add([random.Next(0, 100), random.Next(0, 100), random.Next(0, 100)]);

        for (int generation = 1; generation <= generations; generation++)
        {
            expected.AddRange(population.Select(Score));
            if (generation == generations)
                break;

            // An odd parent out is dropped before the shuffle.
            int[] parents = Enumerable.Range(0, n).Select(_ => Tournament()).ToArray()[..^1];

            for (int i = parents.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (parents[i], parents[j]) = (parents[j], parents[i]);
            }

            List<int[]> children = [];

            for (int i = 0; i < parents.Length; i += 2)
            {
                int[] a = population[parents[i]].ToArray();
                int[] b = population[parents[i + 1]].ToArray();
                int start = twoPoints ? random.Next(2) : random.Next(1, 3);
                int end = 3;
                if (twoPoints)
                    end = random.Next(start + 1, start == 0 ? 3 : 4);

                for (int k = start; k < end; k++)
                    (a[k], b[k]) = (b[k], a[k]);

                children.AddRange([a, b]);
            }

            foreach (int[] child in children)
            {
                for (int k = 0; k < child.Length; k++)
                {
                    if (random.NextDouble() < 0.1)
                        child[k] = random.Next(0, 100);
                }
            }

            children.AddRange(population.OrderByDescending(x => goal == OptimizationGoal.Maximize ? Score(x) : -Score(x)).Take(elites).Select(x => x.ToArray()));
            population = children;
        }

        Assert.Equal(expected, actual);
        Assert.Equal(random.Next(), engineRandom.Next());

        int Tournament()
        {
            int best = random.Next(population.Count);

            for (int i = 0; i < 2; i++)
            {
                int other = random.Next(population.Count);
                if (goal == OptimizationGoal.Maximize ? Score(population[other]) > Score(population[best]) : Score(population[other]) < Score(population[best]))
                    best = other;
            }

            return best;
        }

        static int Score(int[] genes) => (((genes[0] * 100) + genes[1]) * 100) + genes[2];
    }
}