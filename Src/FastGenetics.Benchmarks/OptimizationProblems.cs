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

namespace Genbox.FastGenetics.Benchmarks;

internal static class OptimizationProblems
{
    internal static double OneMax(int populationSize, CancellationToken cancellationToken)
    {
        DefaultRandom random = new DefaultRandom(42);
        IGene[] genes = Enumerable.Range(0, 16).Select(static _ => (IGene)new BoolGene("bit", false)).ToArray();
        return Run(populationSize, genes, static (_, ref entity) =>
        {
            int ones = 0;

            foreach (IGene gene in entity.Genes)
            {
                if (((BoolGene)gene).Value)
                    ones++;
            }

            entity.Fitness = ones;
        }, OptimizationGoal.Maximize, new UniformMutation(0.05), random, cancellationToken);
    }

    internal static double Rastrigin(int populationSize, CancellationToken cancellationToken)
    {
        DefaultRandom random = new DefaultRandom(42);
        IGene[] genes = [new DoubleGene("x", -3, -5.12, 5.12), new DoubleGene("y", 4, -5.12, 5.12)];
        return Run(populationSize, genes, static (_, ref entity) =>
        {
            double x = ((DoubleGene)entity.Genes[0]).Value;
            double y = ((DoubleGene)entity.Genes[1]).Value;
            entity.Fitness = (20 + (x * x) + (y * y)) - (10 * (Math.Cos(2 * Math.PI * x) + Math.Cos(2 * Math.PI * y)));
        }, OptimizationGoal.Minimize, new GaussianMutation(0.3, 0.2), random, cancellationToken);
    }

    internal static double TravelingSalesman(int populationSize, CancellationToken cancellationToken)
    {
        EvolutionOptions config = new EvolutionOptions
        {
            Goal = OptimizationGoal.Minimize,
            PopulationSize = populationSize,
            InitializeByShuffling = true,
            CrossOver = new OrderCrossOver(),
            Mutation = new InversionMutation(0.3),
            Reinsertion = new EliteReinsertion(0.05, true),
            Termination = new MaxGenerationsTermination(100)
        };

        // A star traverses the twelve cities on a unit circle in a deliberately poor order.
        IntGene[] cities = Enumerable.Range(0, 12).Select(static i => new IntGene("city", (i * 5) % 12, 0, 12)).ToArray();
        GeneticEngine<IntGene> engine = new GeneticEngine<IntGene>(config, cities, NullLogger.Instance);
        return engine.Optimize(static tour => TourLength(tour), new XoshiroRandom(42), cancellationToken).Candidates[0].Fitness;
    }

    private static double TourLength(ReadOnlySpan<IntGene> tour)
    {
        double length = 0;
        int previous = tour[tour.Length - 1].Value;

        foreach (IntGene city in tour)
        {
            int steps = Math.Abs(city.Value - previous);
            length += 2 * Math.Sin((Math.PI * steps) / tour.Length);
            previous = city.Value;
        }

        return length;
    }

    private static double Run(int populationSize, IGene[] genes, Simulation<int> simulation, OptimizationGoal goal, IMutation mutation, IRandom random, CancellationToken cancellationToken)
    {
        EvolutionOptions config = new EvolutionOptions { Goal = goal, PopulationSize = populationSize, MaxReturned = 1 };
        GeneticEngine engine = new GeneticEngine(config, genes, NullLogger.Instance);
        config.Selection = new TournamentSelection(3);
        config.CrossOver = new UniformCrossOver();
        config.Mutation = mutation;
        config.Reinsertion = new EliteReinsertion(0.05);
        config.Termination = new MaxGenerationsTermination(100);
        return engine.Optimize([], simulation, random, cancellationToken).Candidates.Single().Fitness;
    }
}