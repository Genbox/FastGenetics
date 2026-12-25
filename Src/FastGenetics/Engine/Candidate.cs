namespace Genbox.FastGenetics.Engine;

/// <summary>A solution found by <see cref="GeneticEngine{TGene}" />.</summary>
/// <typeparam name="T">The type of the genes.</typeparam>
public sealed class Candidate<T>
{
    internal Candidate(T[] genes, double fitness, int generation = 0)
    {
        Genes = genes;
        Fitness = fitness;
        Generation = generation;
    }

    /// <summary>Gets the genes of the solution.</summary>
    public T[] Genes { get; }

    /// <summary>Gets the fitness of the solution.</summary>
    public double Fitness { get; }

    /// <summary>Gets the generation in which the solution got its fitness. The initial population is generation 1.</summary>
    public int Generation { get; }
}