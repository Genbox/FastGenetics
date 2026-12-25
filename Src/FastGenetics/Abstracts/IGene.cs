namespace Genbox.FastGenetics.Abstracts;

/// <summary>A single value in a genome that the engine can change.</summary>
public interface IGene
{
    /// <summary>Gets the name of the gene.</summary>
    string Name { get; }

    /// <summary>Gives the gene a new random value. The new value can be the same as the old one.</summary>
    /// <param name="rng">The source of random numbers.</param>
    void Mutate(IRandom rng);

    /// <summary>Creates an independent copy, including everything that affects later mutations, such as bounds.</summary>
    /// <returns>The copy.</returns>
    IGene Clone();

    /// <summary>Gets a hash code for the value. Genes that are equal by <see cref="HasSameValue" /> must return the same hash code.</summary>
    /// <returns>The hash code.</returns>
    int GetValueHashCode();

    /// <summary>Checks whether another gene has the same value. Caching, duplicate removal and permutation crossover depend on it.</summary>
    /// <param name="other">The gene to compare with.</param>
    /// <returns><see langword="true" /> if the genes are equal; otherwise, <see langword="false" />.</returns>
    bool HasSameValue(IGene other);
}