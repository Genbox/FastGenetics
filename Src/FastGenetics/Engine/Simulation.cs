namespace Genbox.FastGenetics.Engine;

/// <summary>Scores an entity by setting <see cref="Entity.Fitness" />, and optionally <see cref="Entity.Tag" />. It can be called from several threads when <see cref="EvolutionOptions.MaxDegreeOfParallelism" /> allows it.</summary>
/// <typeparam name="T">The type of the shared data.</typeparam>
/// <param name="data">The data passed to <see cref="GeneticEngine.Optimize{T}" />.</param>
/// <param name="entity">The entity to score. Its genes must not be changed.</param>
public delegate void Simulation<T>(ReadOnlySpan<T> data, ref Entity entity);