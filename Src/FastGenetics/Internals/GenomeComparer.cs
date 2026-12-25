using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Internals;

internal sealed class GenomeComparer : IEqualityComparer<Entity>, IEqualityComparer<IGene>
{
    internal static GenomeComparer Instance { get; } = new GenomeComparer();

    public bool Equals(Entity x, Entity y) => x.HasSameGenes(y);

    public int GetHashCode(Entity obj)
    {
        int hash = 17;
        foreach (IGene gene in obj.Genes)
            hash = unchecked((hash * 31) + gene.GetValueHashCode());

        return hash;
    }

    public bool Equals(IGene? x, IGene? y) => ReferenceEquals(x, y) || (x != null && y != null && x.HasSameValue(y));

    public int GetHashCode(IGene obj) => obj.GetValueHashCode();
}