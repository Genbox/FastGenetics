using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.CrossOver;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;
using Genbox.FastGenetics.Misc;
using Genbox.FastGenetics.Mutation;
using Genbox.FastGenetics.Reinsertion;
using Genbox.FastGenetics.Selection;
using Genbox.FastGenetics.Termination;
using Microsoft.Extensions.Logging.Abstractions;

namespace Genbox.FastGenetics.Tests.Termination;

public sealed class TerminationTests
{
    [Fact]
    public void Optimize_WhenRunTwice_ResetsTerminationState()
    {
        EvolutionOptions config = new EvolutionOptions { PopulationSize = 2 };
        GeneticEngine engine = new GeneticEngine(config, [new IntGene("A", 0, 0, 1)], NullLogger.Instance);
        DefaultRandom random = new DefaultRandom(42);
        StagnationTermination termination = new StagnationTermination(2);
        int simulations = 0;

        for (int run = 0; run < 2; run++)
        {
            config.Selection = new TournamentSelection(1);
            config.CrossOver = new OnePointCrossOver();
            config.Mutation = new UniformMutation(0);
            config.Reinsertion = new EliteReinsertion(0);
            config.Termination = termination;
            engine.Optimize(ReadOnlySpan<string>.Empty,
                (_, ref entity) =>
                {
                    simulations++;
                    entity.Fitness = 1;
                }, random, TestContext.Current.CancellationToken);
        }

        //The fitness never improves, so each run stops after 3 generations of 2 entities
        Assert.Equal(2 * 2 * 3, simulations);
    }

    [Fact]
    public void Optimize_WithNestedTermination_ListsEveryMatchedCondition()
    {
        EvolutionOptions options = new EvolutionOptions
        {
            Termination = new AllTermination(new MaxGenerationsTermination(3),
                new AnyTermination(new StagnationTermination(2), new FitnessThresholdTermination(7), new TimeBasedTermination(TimeSpan.FromDays(1))))
        };

        OptimizationResult<Candidate<IntGene>> result = new GeneticEngine<IntGene>(options, [new IntGene("x", 0, -50, 51)]).Optimize(static _ => 7, new DefaultRandom(2), TestContext.Current.CancellationToken);
        Assert.Equal(3, result.Statistics.Generation);
        Assert.Contains(nameof(StagnationTermination), result.TerminationDetails, StringComparison.Ordinal);
        Assert.Contains(nameof(MaxGenerationsTermination), result.TerminationDetails, StringComparison.Ordinal);
        Assert.Contains(nameof(FitnessThresholdTermination), result.TerminationDetails, StringComparison.Ordinal);
        Assert.DoesNotContain(nameof(TimeBasedTermination), result.TerminationDetails, StringComparison.Ordinal);
    }

    [Fact]
    public void Optimize_WithPredicateTermination_ReportsCompletedGenerations()
    {
        List<int> generations = [];
        EvolutionOptions options = new EvolutionOptions { Goal = OptimizationGoal.Minimize, CrossOver = new SimulatedBinaryCrossOver(), Mutation = new PolynomialMutation(0.1) };
        options.Termination = new PredicateTermination(p => p.Generation == 3);
        options.PopulationSize = 8;
        options.GenerationCompleted = p => generations.Add(p.Generation);
        GeneticEngine<DoubleGene> engine = new GeneticEngine<DoubleGene>(options, [new DoubleGene("x", 0.5)]);
        OptimizationResult<Candidate<DoubleGene>> result = engine.Optimize(static row => row[0].Value, new XoshiroRandom(3), TestContext.Current.CancellationToken);
        Assert.Equal([1, 2, 3], generations);
        Assert.Equal(TerminationReason.Condition, result.TerminationReason);
        Assert.Equal(24, result.Statistics.Evaluations);
        Assert.All(result.Candidates, c => Assert.InRange(c.Generation, 1, result.Statistics.Generation));
    }

    [Fact]
    public void Process_WithCombinedTerminations_AdvancesEveryChild()
    {
        AllTermination combined = new AllTermination(new MaxGenerationsTermination(3), new CountTermination(3));

        for (int run = 0; run < 2; run++)
        {
            Assert.Null(combined.Process(new GenerationProgress(1, 1)));
            Assert.Null(combined.Process(new GenerationProgress(2, 1)));
            Assert.Equal(TerminationReason.Condition, combined.Process(new GenerationProgress(3, 1)));
        }

        CountTermination counter = new CountTermination(2);
        AnyTermination any = new AnyTermination(new MaxGenerationsTermination(1), counter);
        Assert.Equal(TerminationReason.GenerationLimit, any.Process(new GenerationProgress(1, 5)));
        Assert.Equal(TerminationReason.Condition, counter.Process(new GenerationProgress(2, 5)));
        Assert.Throws<ArgumentException>(() => new AnyTermination());
        Assert.Throws<ArgumentNullException>(() => new AllTermination(null!));
    }

    [Fact]
    public void Process_WithElapsedTime_StopsAtLimit()
    {
        TimeBasedTermination termination = new TimeBasedTermination(TimeSpan.FromMilliseconds(200));

        Assert.Equal(TerminationReason.TimeLimit, termination.Process(new GenerationProgress(1, 0, duration: TimeSpan.FromMilliseconds(200))));

        Assert.Null(termination.Process(new GenerationProgress(0, 0)));
    }

    private sealed class CountTermination(int calls) : ITermination
    {
        private int _count;

        public TerminationReason? Process(GenerationProgress statistics)
        {
            if (statistics.Generation == 1)
                _count = 0;

            return ++_count >= calls ? TerminationReason.Condition : null;
        }
    }
}