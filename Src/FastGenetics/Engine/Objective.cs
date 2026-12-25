namespace Genbox.FastGenetics.Engine;

/// <summary>Computes the fitness of a genome. It can be called from several threads when <see cref="Engine.EvolutionOptions.MaxDegreeOfParallelism" /> allows it.</summary>
/// <typeparam name="T">The type of the genes.</typeparam>
/// <param name="genome">The genes to score. They are only valid during the call and must not be changed.</param>
/// <returns>The fitness. A genome with a NaN fitness is never returned as a result.</returns>
public delegate double Objective<T>(ReadOnlySpan<T> genome);