using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Internals;

namespace Genbox.FastGenetics.Genes;

/// <summary>A Boolean gene. A mutation gives it <see langword="true" /> or <see langword="false" /> with equal probability, so it keeps its value half of the time. Use <see cref="Mutation.BitFlipMutation" /> to always change it.</summary>
/// <param name="name">The name of the gene.</param>
/// <param name="value">The initial value.</param>
public sealed class BoolGene(string name, bool value) : Gene<bool>(name, value), IReusableGene
{
    /// <inheritdoc />
    public override void Mutate(IRandom rng)
    {
        ArgumentNullException.ThrowIfNull(rng);

        Value = rng.Next(2) != 0;
    }

    /// <inheritdoc />
    public override IGene Clone() => new BoolGene(Name, Value);

    bool IReusableGene.TryCopyFrom(IGene source)
    {
        if (source is not BoolGene gene)
            return false;

        CopyFrom(gene);
        return true;
    }
}