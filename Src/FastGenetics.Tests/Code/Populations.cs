using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;

namespace Genbox.FastGenetics.Tests.Code;

// Populations whose rows are told apart by a single integer gene.
internal static class Populations
{
    internal static StaticArray<Entity> Pool(params (int Tag, double Fitness)[] rows)
    {
        StaticArray<Entity> pool = new StaticArray<Entity>(rows.Length);
        foreach ((int tag, double fitness) in rows)
            pool.Add(new Entity([new IntGene("x", tag)]) { Tag = tag, Fitness = fitness });

        return pool;
    }

    internal static int[] Tags(StaticArray<Entity> pool) => pool.Select(static e => ((IntGene)e.Genes[0]).Value).ToArray();
}