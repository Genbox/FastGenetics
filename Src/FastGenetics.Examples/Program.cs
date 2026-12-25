using Genbox.FastGenetics.CrossOver;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;
using Genbox.FastGenetics.Misc;
using Genbox.FastGenetics.Mutation;
using Genbox.FastGenetics.Termination;

namespace Genbox.FastGenetics.Examples;

internal static class Program
{
    // Finds the x and y that minimize (x - 1)^2 + (y + 2)^2. The answer is x = 1, y = -2.
    private static int Main()
    {
        EvolutionOptions options = new EvolutionOptions
        {
            // Fitness is an error here, so lower is better. The default is to maximize.
            Goal = OptimizationGoal.Minimize,

            // The number of candidates in each generation.
            PopulationSize = 64,

            // Both operators work on real numbers. Crossover blends two parents, and mutation nudges about 10% of the genes.
            CrossOver = new SimulatedBinaryCrossOver(),
            Mutation = new PolynomialMutation(0.1),

            // Stop after 60 generations.
            Termination = new MaxGenerationsTermination(60)
        };

        // Each gene has a name, a starting value and the range to search. The start is deliberately far from the answer.
        DoubleGene[] genes = [new DoubleGene("x", -2, -5, 5), new DoubleGene("y", 3, -5, 5)];
        GeneticEngine<DoubleGene> engine = new GeneticEngine<DoubleGene>(options, genes);

        // A fixed seed makes every run give the same result.
        OptimizationResult<Candidate<DoubleGene>> result = engine.Optimize(Error, new XoshiroRandom(42));

        // Candidates are sorted with the best first.
        Candidate<DoubleGene> winner = result.Candidates[0];
        Console.WriteLine($"x = {winner.Genes[0].Value:F4}, y = {winner.Genes[1].Value:F4}, error = {winner.Fitness:G5}");

        // The Native AOT workflow runs this example and fails on a nonzero exit code.
        return winner.Fitness < 0.1 ? 0 : 1;
    }

    // The engine calls this for every candidate. Genes arrive in the order they were given to the engine.
    private static double Error(ReadOnlySpan<DoubleGene> genes)
    {
        double x = genes[0].Value - 1;
        double y = genes[1].Value + 2;
        return (x * x) + (y * y);
    }
}