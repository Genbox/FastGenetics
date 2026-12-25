using System.Diagnostics.CodeAnalysis;
using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Abstracts;

/// <summary>Chooses the parents of the next generation.</summary>
public interface ISelection
{
    /// <summary>Appends the indices of the selected parents to a list. The same index can be added more than once. The engine needs at least two parents and pairs them in list order.</summary>
    /// <param name="population">The scored population to select from.</param>
    /// <param name="parents">The list that receives indices in <paramref name="population" />.</param>
    /// <param name="maxParents">The largest number of parents to add.</param>
    /// <param name="context">The state of the current run.</param>
    [SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "The engine reuses one List<int> of parent indices per generation; implementations append to it without interface dispatch.")]
    void Process(StaticArray<Entity> population, List<int> parents, int maxParents, EvolutionContext context);
}