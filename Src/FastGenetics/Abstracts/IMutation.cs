using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Abstracts;

/// <summary>Makes random changes to children after crossover.</summary>
public interface IMutation
{
    /// <summary>Mutates the genes of one child in place.</summary>
    /// <param name="entity">The child to mutate.</param>
    /// <param name="context">The state of the current run.</param>
    void Mutate(Entity entity, EvolutionContext context);
}