using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Tests.Code;

internal static class OperatorExtensions
{
    internal static StaticArray<Entity> Cross(this ICrossOver crossover, Entity left, Entity right, EvolutionContext context)
    {
        Entity first = new Entity(left.Genes);
        Entity second = new Entity(right.Genes);
        crossover.Cross(left, right, first, second, context);
        return new StaticArray<Entity>(2) { first, second };
    }
}