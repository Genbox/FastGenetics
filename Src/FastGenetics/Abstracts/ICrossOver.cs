using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Abstracts;

/// <summary>Combines the genes of two parents into two children.</summary>
public interface ICrossOver
{
    /// <summary>Sets every gene of both children with <see cref="Entity.SetGene" />. The children may hold leftover genes until then. The parents must not be changed.</summary>
    /// <param name="left">The first parent.</param>
    /// <param name="right">The second parent. It has as many genes as <paramref name="left" />.</param>
    /// <param name="first">The first child.</param>
    /// <param name="second">The second child.</param>
    /// <param name="context">The state of the current run.</param>
    void Cross(Entity left, Entity right, Entity first, Entity second, EvolutionContext context);
}