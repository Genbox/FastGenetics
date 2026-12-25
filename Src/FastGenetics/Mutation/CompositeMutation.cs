using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Mutation;

/// <summary>Applies one of several mutations to each child, chosen at random by weight.</summary>
public sealed class CompositeMutation : IMutation
{
    private readonly (double Limit, IMutation Mutation)[] _choices;

    /// <summary>Creates a composite mutation.</summary>
    /// <param name="choices">The mutations and their weights. A mutation with twice the weight is chosen twice as often. Weights must be finite and greater than 0.</param>
    /// <exception cref="ArgumentException"><paramref name="choices" /> is empty, or contains a null mutation or an invalid weight.</exception>
    public CompositeMutation(params (double Weight, IMutation Mutation)[] choices)
    {
        if (choices == null || choices.Length == 0)
            throw new ArgumentException("Provide at least one mutation.", nameof(choices));

        _choices = new (double, IMutation)[choices.Length];
        double sum = 0;

        for (int i = 0; i < choices.Length; i++)
        {
            (double weight, IMutation mutation) = choices[i];
            sum += weight;
            if (!(weight > 0) || double.IsInfinity(sum) || mutation == null)
                throw new ArgumentException("Provide mutations with positive finite weights and a finite total.", nameof(choices));

            _choices[i] = (sum, mutation);
        }
    }

    internal ReadOnlySpan<(double Limit, IMutation Mutation)> Choices => _choices;

    /// <inheritdoc />
    public void Mutate(Entity entity, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        double draw = context.Random.NextDouble() * _choices[_choices.Length - 1].Limit;
        int index = 0;
        while (index < _choices.Length - 1 && draw >= _choices[index].Limit)
            index++;

        _choices[index].Mutation.Mutate(entity, context);
    }
}