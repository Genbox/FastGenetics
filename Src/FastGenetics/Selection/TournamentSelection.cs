using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Selection;

/// <summary>Tournament Selection is a selection method in genetic algorithms where a small group of individuals (a tournament) is randomly chosen, and the best individual from the group is selected for reproduction. This process is repeated until the desired number of parents is selected.</summary>
public sealed class TournamentSelection : ISelection
{
    private readonly int _tournamentSize;

    /// <summary>Creates a tournament selection.</summary>
    /// <param name="tournamentSize">The number of entities in each tournament. Must be at least 1.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tournamentSize" /> is less than 1.</exception>
    public TournamentSelection(int tournamentSize)
    {
        if (tournamentSize < 1)
            throw new ArgumentOutOfRangeException(nameof(tournamentSize), tournamentSize, "Must be at least 1.");

        _tournamentSize = tournamentSize;
    }

    /// <inheritdoc />
    public void Process(StaticArray<Entity> population, List<int> parents, int maxParents, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(population);
        ArgumentNullException.ThrowIfNull(parents);

        for (int i = 0; i < maxParents; i++)
        {
            int best = context.Random.Next(population.Count);

            for (int j = 1; j < _tournamentSize; j++)
            {
                int challenger = context.Random.Next(population.Count);
                if (context.Score(population[challenger]).CompareTo(context.Score(population[best])) > 0)
                    best = challenger;
            }

            parents.Add(best);
        }
    }
}