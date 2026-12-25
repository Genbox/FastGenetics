using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Abstracts;

/// <summary>Decides which entities make up the next generation. The base methods do nothing, so only the children survive.</summary>
public abstract class SurvivorSelection
{
    /// <summary>Changes the children before they are scored, for example by adding copies of parents. Afterwards the engine fills any missing entities with new ones.</summary>
    /// <param name="population">The current population, which is already scored.</param>
    /// <param name="newPopulation">The mutated children, which are not scored yet. It has room for twice the configured population size.</param>
    /// <param name="context">The state of the current run.</param>
    public virtual void Prepare(StaticArray<Entity> population, StaticArray<Entity> newPopulation, EvolutionContext context) {}

    /// <summary>Reduces the new population after it is scored. The engine does not call it for the initial population.</summary>
    /// <param name="candidates">The scored entities. Entities removed from it do not survive.</param>
    /// <param name="context">The state of the current run.</param>
    public virtual void Select(StaticArray<Entity> candidates, EvolutionContext context) {}
}