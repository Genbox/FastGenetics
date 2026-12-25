using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;
using Genbox.FastGenetics.Misc;
using Genbox.FastGenetics.Mutation;
using Genbox.FastGenetics.Reinsertion;
using Genbox.FastGenetics.Selection;
using Genbox.FastGenetics.Termination;
using Genbox.FastGenetics.Tests.Code;
using Microsoft.Extensions.Logging.Abstractions;
using static Genbox.FastGenetics.Engine.OptimizationGoal;
using static Genbox.FastGenetics.Tests.Code.Populations;

namespace Genbox.FastGenetics.Tests.Reinsertion;

public sealed class ReinsertionTests
{
    [Fact]
    public void Optimize_WhenRestartedAfterStagnation_KeepsOnlyBestGenome()
    {
        List<int> seen = [];
        EvolutionOptions options = new EvolutionOptions { PopulationSize = 4, MaxReturned = 3, Reinsertion = new RestartReinsertion(2), Termination = new MaxGenerationsTermination(4), Mutation = new UniformMutation(0) };
        new GeneticEngine(options, [new IntGene("x", 0, 0, 1000)], NullLogger.Instance).Optimize<int>([], (_, ref entity) =>
        {
            // The first generation holds the best score, so later ones are stagnant.
            seen.Add(((IntGene)entity.Genes[0]).Value);
            entity.Fitness = seen.Count == 2 ? 9 : seen.Count % 4;
        }, new XoshiroRandom(2), TestContext.Current.CancellationToken);

        // Two stagnant generations restart the population before the fourth one.
        Assert.Empty(seen[4..12].Except(seen[..4]));
        Assert.Equal(seen[1], seen[12]);
        Assert.Empty(seen[13..].Intersect(seen[..12]));
    }

    [Fact]
    public void Optimize_WithFullEliteReinsertion_ReturnsCandidates()
    {
        EvolutionOptions config = new EvolutionOptions { PopulationSize = 10, Reinsertion = new EliteReinsertion(1), Termination = new MaxGenerationsTermination(20) };
        GeneticEngine engine = new GeneticEngine(config, [new IntGene("A", 0, 0, 1_000_000)], NullLogger.Instance);
        Entity[] result = engine.Optimize(ReadOnlySpan<string>.Empty,
            static (_, ref entity) => entity.Fitness = ((IntGene)entity.Genes[0]).Value, new DefaultRandom(42), TestContext.Current.CancellationToken).Candidates;

        Assert.NotEmpty(result);
    }

    [Fact]
    public void Optimize_WithImmigrantRate_ReplacesConfiguredFraction()
    {
        EvolutionOptions config = new EvolutionOptions
        {
            PopulationSize = 4,
            Selection = new EliteSelection(1),
            InitialPopulation = [[new IntGene("x", 0)], [new IntGene("x", 0)], [new IntGene("x", 0)], [new IntGene("x", 0)]],
            CrossoverProbability = 0, Mutation = new UniformMutation(0),
            Reinsertion = new ImmigrantReinsertion(0.5), TrackDiversity = true, Termination = new MaxGenerationsTermination(2)
        };

        GeneticEngine<IntGene> engine = new GeneticEngine<IntGene>(config, [new IntGene("x", 0)], NullLogger.Instance);
        OptimizationResult<Candidate<IntGene>> result = engine.Optimize(static genes => genes[0].Value, new ScriptedRandom([], [1, 2]), TestContext.Current.CancellationToken);

        Assert.Equal(0.75, result.Statistics.Diversity);
        Assert.Equal(2, result.Statistics.BestFitness);
    }

    [Fact]
    public void Prepare_WithEachPolicy_KeepsDocumentedRows()
    {
        (int, double)[] old = [(1, 5), (2, double.NaN), (3, 9), (4, 5), (5, double.NegativeInfinity)];
        (int, double)[] young = [(11, 0), (12, 0), (13, 0), (14, 0), (15, 0)];

        // Children first, then the best parents. Ties keep their order.
        Assert.Equal([11, 12, 13, 14, 15, 3, 1], Prepare(new EliteReinsertion(0.5), Maximize));
        Assert.Equal([11, 12, 13, 5, 1], Prepare(new EliteReinsertion(0.5, true), Minimize));
        Assert.Equal([11, 12, 13, 14, 15], Prepare(new EliteReinsertion(0.19), Maximize));
        Assert.Equal([11, 12, 13, 14, 15], Prepare(new PureReinsertion(), Maximize));

        StaticArray<Entity> children = Pool(old);
        new FitnessBasedReinsertion().Select(children, new EvolutionContext(new ScriptedRandom([], []), 3));
        Assert.Equal([3, 1, 4], Tags(children));

        // Parents are copied, because later changes to a survivor must not reach them.
        StaticArray<Entity> parents = Pool(old);
        children = new StaticArray<Entity>(5);
        new FitnessBasedReinsertion().Prepare(parents, children, Context(Maximize));
        Assert.Equal([1, 2, 3, 4, 5], Tags(children));
        Assert.NotSame(parents[0].Genes[0], children[0].Genes[0]);

        int[] Prepare(SurvivorSelection reinsertion, OptimizationGoal goal, params int[] draws)
        {
            StaticArray<Entity> next = new StaticArray<Entity>(20);
            foreach (Entity child in Pool(young))
                next.Add(child);

            reinsertion.Prepare(Pool(old), next, Context(goal, draws));
            return Tags(next);
        }

        static EvolutionContext Context(OptimizationGoal goal, params int[] draws) => new EvolutionContext(new ScriptedRandom([], draws), 5, goal);
    }
}