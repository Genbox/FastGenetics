using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Internals.Operators;

internal readonly struct SelectionWeights
{
    private readonly EvolutionContext _context;
    private readonly bool _minimize;
    private readonly double _scale;
    private readonly double _worst;
    private readonly bool _hasOptimum;
    private readonly bool _equal;

    internal SelectionWeights(StaticArray<Entity> population, EvolutionContext context)
    {
        _context = context;
        _minimize = context.Goal == OptimizationGoal.Minimize;
        double max = double.NegativeInfinity;
        double min = double.PositiveInfinity;

        for (int i = 0; i < population.Count; i++)
        {
            double value = Value(population[i]);
            if (double.IsNaN(value))
                continue;

            if (_minimize ? double.IsNegativeInfinity(value) : double.IsPositiveInfinity(value))
                _hasOptimum = true;

            if (!double.IsInfinity(value))
            {
                min = Math.Min(min, value);
                max = Math.Max(max, value);
            }
        }

        _equal = min.CompareTo(max) == 0;
        _scale = _minimize ? Math.Max(Math.Abs(min), Math.Abs(max)) : max;
        _worst = _scale > 0 ? max / _scale : 0;
    }

    internal double Get(Entity entity)
    {
        double value = Value(entity);
        if (double.IsNaN(value))
            return 0;

        if (_hasOptimum)
        {
            bool best = _minimize ? double.IsNegativeInfinity(value) : double.IsPositiveInfinity(value);
            return best ? 1 : 0;
        }

        if (double.IsInfinity(value))
            return 0;

        if (_minimize)
            return _equal ? 1 : _worst - (value / _scale);

        return value > 0 ? value / _scale : 0;
    }

    // The weights depend on the sign, so undo the negation that Score applies when minimizing.
    private double Value(Entity entity) => _minimize ? -_context.Score(entity) : _context.Score(entity);
}