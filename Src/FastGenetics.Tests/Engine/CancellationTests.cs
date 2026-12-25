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

public sealed class CancellationTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Optimize_WhenCanceledDuringFitness_SkipsGenerationCallback(int parallelism)
    {
        using CancellationTokenSource source = new CancellationTokenSource();
        Action cancel = source.Cancel;
        int callbacks = 0;
        EvolutionOptions config = new EvolutionOptions { MaxDegreeOfParallelism = parallelism, GenerationCompleted = _ => callbacks++ };

        OperationCanceledException exception = Assert.ThrowsAny<OperationCanceledException>(() =>
            Run(config, (_, ref e) =>
            {
                e.Fitness = 1;
                cancel();
            }, source.Token));

        Assert.Equal(source.Token, exception.CancellationToken);
        Assert.Equal(0, callbacks);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Optimize_WhenCanceledInGenerationCallback_ThrowsAfterOneGeneration(int parallelism)
    {
        using CancellationTokenSource source = new CancellationTokenSource();
        Action cancel = source.Cancel;
        EvolutionOptions config = new EvolutionOptions { PopulationSize = 10, MaxDegreeOfParallelism = parallelism };
        int evaluations = 0;
        config.GenerationCompleted = progress =>
        {
            Assert.Null(progress.BestFitness);
            cancel();
        };

        OperationCanceledException exception = Assert.Throws<OperationCanceledException>(() => Run(config, (_, ref e) =>
        {
            Interlocked.Increment(ref evaluations);
            e.Fitness = double.NaN;
        }, source.Token));

        Assert.Equal(source.Token, exception.CancellationToken);
        Assert.Equal(10, evaluations);
    }

    [Fact]
    public void Optimize_WithPreCanceledToken_ThrowsWithoutEvaluating()
    {
        CancellationToken token = new CancellationToken(true);
        Assert.Throws<OperationCanceledException>(() => Run(new EvolutionOptions(), static (_, ref _) => throw new InvalidOperationException(), token));
    }

    private static Entity[] Run(EvolutionOptions config, Simulation<int> simulation, CancellationToken cancellationToken)
    {
        GeneticEngine engine = new GeneticEngine(config, [new IntGene("x", 0)], NullLogger.Instance);
        DefaultRandom random = new DefaultRandom(42);
        config.Selection = new TournamentSelection(2);
        config.CrossOver = new OnePointCrossOver();
        config.Mutation = new UniformMutation(0.1);
        config.Reinsertion = new EliteReinsertion(0);
        config.Termination = new MaxGenerationsTermination(10);
        return engine.Optimize([], simulation, random, cancellationToken).Candidates;
    }
}