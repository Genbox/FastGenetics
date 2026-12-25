using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;
using Genbox.FastGenetics.Internals.Run;
using Genbox.FastGenetics.Termination;
using Genbox.FastGenetics.Tests.Code;
using Microsoft.Extensions.Logging.Abstractions;
using static Genbox.FastGenetics.Tests.Code.Populations;

namespace Genbox.FastGenetics.Tests.Internals;

public sealed class PopulationDiversityTests
{
    [Fact]
    public void Optimize_WhenUniqueGenomesRunOut_StopsReplacingDuplicates()
    {
        EvolutionOptions config = new EvolutionOptions
        {
            PopulationSize = 4,
            EliminateDuplicates = true,
            Termination = new MaxGenerationsTermination(1)
        };

        // The second row becomes the other value. The last two rows each use all eight attempts.
        GeneticEngine<BoolGene> engine = new GeneticEngine<BoolGene>(config, [new BoolGene("b", false)], NullLogger.Instance);
        OptimizationResult<Candidate<BoolGene>> result = engine.Optimize(static genes => genes[0].Value ? 1 : 0,
            new ScriptedRandom([], [0, 0, 0, 1, .. Enumerable.Repeat(1, 16)]), TestContext.Current.CancellationToken);

        Assert.Equal(2, result.Statistics.DistinctGenomes);
        Assert.Equal(0.5, result.Statistics.Diversity);
        Assert.Equal(4, result.Statistics.Evaluations);
    }

    [Fact]
    public void ReplaceDuplicates_WithFixedDraws_ReplacesDuplicates()
    {
        // The second row gets eight attempts. The first run finds a new value on the last one, the second run gives up.
        Assert.Equal("5 7", Replace(5, 5, 5, 5, 5, 5, 5, 7));
        Assert.Equal("5 5", Replace(5, 5, 5, 5, 5, 5, 5, 5));
        Assert.Equal("5 6", Replace(6));

        static string Replace(params int[] draws)
        {
            StaticArray<Entity> population = Pool((5, 0), (5, 0));
            ScriptedRandom source = new ScriptedRandom([], draws);
            EvolutionOptions options = new EvolutionOptions { EliminateDuplicates = true };
            new PopulationDiversity(options, new EvolutionContext(source, 2) { Template = [new IntGene("x", 0, 0, 10)] }).ReplaceDuplicates(population);
            Assert.True(source.Exhausted);
            return string.Join(' ', Tags(population));
        }
    }
}