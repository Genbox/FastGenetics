using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Reinsertion;

/// <summary>Starts over with new random entities when the search is stuck. Only the best solution found so far is kept.</summary>
/// <param name="stagnantGenerations">The number of generations without improvement between restarts. Must be greater than 0.</param>
/// <param name="inner">The reinsertion to apply in the other generations, or null to keep only the children.</param>
/// <exception cref="ArgumentOutOfRangeException"><paramref name="stagnantGenerations" /> is not greater than 0.</exception>
public sealed class RestartReinsertion(int stagnantGenerations, SurvivorSelection? inner = null) : SurvivorSelection
{
    private readonly int _interval = stagnantGenerations > 0 ? stagnantGenerations : throw new ArgumentOutOfRangeException(nameof(stagnantGenerations));

    /// <inheritdoc />
    public override void Select(StaticArray<Entity> candidates, EvolutionContext context) => inner?.Select(candidates, context);

    /// <inheritdoc />
    public override void Prepare(StaticArray<Entity> population, StaticArray<Entity> newPopulation, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(newPopulation);
        ArgumentNullException.ThrowIfNull(context);
        int stagnant = context.Statistics.StagnantGenerations;

        if (stagnant == 0 || stagnant % _interval != 0)
        {
            inner?.Prepare(population, newPopulation, context);
            return;
        }

        newPopulation.TrimTo(0);
        if (context.Leader is {} leader)
            newPopulation.Add(Entity.Copy(newPopulation.NextSlot(0), leader));
    }
}