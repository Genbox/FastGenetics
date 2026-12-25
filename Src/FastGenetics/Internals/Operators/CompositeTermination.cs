using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Termination;

namespace Genbox.FastGenetics.Internals.Operators;

internal sealed class CompositeTermination
{
    private readonly ITermination[] _conditions;
    private readonly TerminationReason?[] _reasons;

    internal CompositeTermination(ITermination[] conditions)
    {
        ArgumentNullException.ThrowIfNull(conditions);
        if (conditions.Length == 0 || Array.IndexOf(conditions, null) >= 0)
            throw new ArgumentException("Supply at least one condition and no null elements.", nameof(conditions));

        _conditions = [.. conditions];
        _reasons = new TerminationReason?[conditions.Length];
    }

    internal TerminationReason?[] Process(GenerationProgress statistics)
    {
        // Every stateful child needs every generation.
        for (int i = 0; i < _conditions.Length; i++)
            _reasons[i] = _conditions[i].Process(statistics);

        return _reasons;
    }

    public override string ToString() => string.Join(", ", _conditions.Where((_, i) => _reasons[i] != null));
}