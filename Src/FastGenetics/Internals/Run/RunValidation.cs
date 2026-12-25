using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;
using Genbox.FastGenetics.Internals.Helpers;
using Genbox.FastGenetics.Internals.Operators;
using Genbox.FastGenetics.Mutation;

namespace Genbox.FastGenetics.Internals.Run;

internal sealed class RunValidation(EvolutionOptions options, IGene[] template)
{
    private readonly HashSet<IGene> _members = new HashSet<IGene>(GenomeComparer.Instance);
    private bool _permutation;

    internal void Operators(ICrossOver crossover, IMutation mutation)
    {
        if (options.CrossoverProbability > 0)
        {
            CheckGenes(crossover);
            _permutation = OperatorHelper.Traits(crossover).HasFlag(OperatorTraits.NeedsPermutation);
        }

        if (_permutation)
            CheckPermutation(template, "template");

        CheckMutation(mutation);
    }

    private void CheckMutation(IMutation mutation)
    {
        if (mutation is CompositeMutation composite)
        {
            foreach ((double Limit, IMutation Mutation) choice in composite.Choices)
                CheckMutation(choice.Mutation);

            return;
        }

        CheckGenes(mutation);
        if (_permutation && OperatorHelper.Traits(mutation).HasFlag(OperatorTraits.ChangesValues))
            throw new InvalidOperationException($"{mutation.GetType().Name} can change permutation membership. Choose a permutation-preserving mutation.");
    }

    private void CheckGenes(object op)
    {
        OperatorTraits traits = OperatorHelper.Traits(op);
        if (traits.HasFlag(OperatorTraits.NeedsRealGenes) && !template.Any(static gene => gene is IRealGene))
            throw new InvalidOperationException($"{op.GetType().Name} requires real genes.");

        if (traits.HasFlag(OperatorTraits.NeedsBoolGenes) && !template.Any(static gene => gene is BoolGene))
            throw new InvalidOperationException($"{op.GetType().Name} requires Boolean genes.");
    }

    internal static void Parents(List<int> parents, int count, int limit)
    {
        if (parents.Count < 2 || parents.Count > limit)
            throw new InvalidOperationException("Selection must return at least two parents within the population limit.");

        foreach (int index in parents)
        {
            if (index < 0 || index >= count)
                throw new InvalidOperationException("Selection returned an invalid parent index.");
        }
    }

    internal void Population(StaticArray<Entity> population)
    {
        for (int i = 0; i < population.Count; i++)
        {
            IGene[] genes = population[i].Genes;
            if (genes == null || genes.Length != template.Length || Array.IndexOf(genes, null) >= 0)
                throw new InvalidOperationException($"Invalid genome at candidate {i}.");

            if (_permutation)
                CheckPermutation(genes, "population");
        }
    }

    private void CheckPermutation(IGene[] genes, string stage)
    {
        _members.Clear();
        _members.UnionWith(template);

        foreach (IGene gene in genes)
        {
            if (!_members.Remove(gene))
                throw new InvalidOperationException($"Invalid permutation in {stage}. Expected each template gene exactly once.");
        }
    }
}