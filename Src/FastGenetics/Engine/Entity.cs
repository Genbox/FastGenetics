using System.Diagnostics.CodeAnalysis;
using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Internals;

namespace Genbox.FastGenetics.Engine;

/// <summary>A member of the population. Copying the struct does not copy its genes.</summary>
[SuppressMessage("Performance", "CA1815:Override equals and operator equals on value types", Justification = "An entity is a mutable population slot without value equality; HasSameGenes compares genes.")]
public struct Entity
{
    /// <summary>Creates an entity with copies of the genes.</summary>
    /// <param name="genes">The genes to copy.</param>
    /// <exception cref="ArgumentNullException"><paramref name="genes" /> is null.</exception>
    public Entity(IGene[] genes)
    {
        ArgumentNullException.ThrowIfNull(genes);

        Genes = (IGene[])genes.Clone();
        for (int i = 0; i < genes.Length; i++)
            Genes[i] = genes[i].Clone();
    }

    /// <summary>Gets the generation in which the entity was first scored, or 0 if it has not been scored. In the final results, it is the generation in which the entity got its fitness. The initial population is generation 1.</summary>
    public int Generation { get; internal set; }

    /// <summary>Gets how much the entity violates the constraints, as returned by <see cref="EvolutionOptions.ConstraintViolation" />. It is 0 when the entity is valid.</summary>
    public double Violation { get; internal set; }

    /// <summary>Gets or sets the fitness. It is 0 when scoring starts. Use <see cref="EvolutionContext.Score" /> to compare entities, as it also accounts for constraints and the goal.</summary>
    public double Fitness { get; set; }

    // The position among valid and invalid entities. Only set when there are constraints.
    internal double Rank { get; set; }

    /// <summary>Gets the genes.</summary>
    public IGene[] Genes { get; private set; }

    /// <summary>Gets or sets a number for the application to use. The engine keeps it together with the fitness and does not read it.</summary>
    public int Tag { get; set; }

    internal static Entity Prepare(Entity slot, IGene[] template)
    {
        if (slot.Genes == null || slot.Genes.Length != template.Length || slot.Genes.GetType() != template.GetType())
        {
            IGene[] buffer = (IGene[])template.Clone();
            Array.Clear(buffer, 0, buffer.Length);
            return new Entity { Genes = buffer };
        }

        slot.Generation = 0;
        slot.Violation = 0;
        slot.Rank = 0;
        slot.Fitness = 0;
        slot.Tag = 0;
        return slot;
    }

    internal static Entity Copy(Entity slot, Entity source)
    {
        Entity copy = CopyGenes(slot, source.Genes);
        copy.Generation = source.Generation;
        copy.Violation = source.Violation;
        copy.Rank = source.Rank;
        copy.Fitness = source.Fitness;
        copy.Tag = source.Tag;
        return copy;
    }

    internal static Entity CopyGenes(Entity slot, IGene[] genes)
    {
        Entity copy = Prepare(slot, genes);
        for (int i = 0; i < genes.Length; i++)
            copy.SetGene(i, genes[i]);

        return copy;
    }

    /// <summary>Copies a gene into this entity. It reuses the gene that is already there when it can.</summary>
    /// <param name="index">The position to set.</param>
    /// <param name="source">The gene to copy.</param>
    /// <exception cref="ArgumentNullException"><paramref name="source" /> is null.</exception>
    public readonly void SetGene(int index, IGene source)
    {
        ArgumentNullException.ThrowIfNull(source);

        if (Genes[index] is not IReusableGene target || !target.TryCopyFrom(source))
            Genes[index] = source.Clone();
    }

    internal readonly void ForceMutate(IRandom random)
    {
        foreach (IGene gene in Genes)
            gene.Mutate(random);
    }

    internal readonly bool HasSameGenes(Entity other)
    {
        if (Genes.Length != other.Genes.Length)
            return false;

        for (int i = 0; i < Genes.Length; i++)
        {
            if (!Genes[i].HasSameValue(other.Genes[i]))
                return false;
        }

        return true;
    }
}