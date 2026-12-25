using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Termination;

/// <summary>Stops when a custom condition is met.</summary>
/// <param name="predicate">The function that returns <see langword="true" /> to stop. It is called after each generation.</param>
public sealed class PredicateTermination(Func<GenerationProgress, bool> predicate) : ITermination
{
    private readonly Func<GenerationProgress, bool> _predicate = predicate ?? throw new ArgumentNullException(nameof(predicate));

    /// <inheritdoc />
    public TerminationReason? Process(GenerationProgress statistics) => _predicate(statistics) ? TerminationReason.Condition : null;

    /// <inheritdoc />
    public override string ToString() => nameof(PredicateTermination);
}