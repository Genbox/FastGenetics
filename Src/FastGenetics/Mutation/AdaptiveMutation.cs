using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Helpers;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.Mutation;

/// <summary>Mutates each gene independently with a probability that grows while the best fitness does not improve.</summary>
public sealed class AdaptiveMutation : IMutation, IOperatorTraits
{
    private readonly double _max;
    private readonly double _min;
    private readonly int _window;

    /// <summary>Creates an adaptive mutation.</summary>
    /// <param name="minimumRate">The probability, from 0 to 1, right after an improvement.</param>
    /// <param name="maximumRate">The probability, from <paramref name="minimumRate" /> to 1, when the search is stuck.</param>
    /// <param name="stagnantGenerations">The number of generations without improvement before the probability reaches <paramref name="maximumRate" />. Must be greater than 0.</param>
    /// <exception cref="ArgumentOutOfRangeException">A rate is not between 0 and 1, <paramref name="maximumRate" /> is less than <paramref name="minimumRate" />, or <paramref name="stagnantGenerations" /> is not greater than 0.</exception>
    public AdaptiveMutation(double minimumRate, double maximumRate, int stagnantGenerations)
    {
        _min = Guard.Fraction(minimumRate);
        _max = Guard.Fraction(maximumRate);
        if (_max < _min)
            throw new ArgumentOutOfRangeException(nameof(maximumRate));

        if (stagnantGenerations <= 0)
            throw new ArgumentOutOfRangeException(nameof(stagnantGenerations));

        _window = stagnantGenerations;
    }

    /// <inheritdoc />
    public void Mutate(Entity entity, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        UniformMutation.Apply(entity, context, Rate(context.Statistics.StagnantGenerations));
    }

    OperatorTraits IOperatorTraits.Traits => _max > 0 ? OperatorTraits.ChangesValues : OperatorTraits.None;

    private double Rate(int stagnant) => stagnant >= _window ? _max : _min + ((_max - _min) * (stagnant / (double)_window));
}