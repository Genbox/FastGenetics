using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Internals.Operators;

namespace Genbox.FastGenetics.Selection;

/// <summary>
/// Boltzmann Selection is a method that dynamically adjusts selection pressure using a temperature parameter. Unlike traditional selection methods that fix selection probabilities based on fitness, Boltzmann Selection gradually shifts from exploration (randomness) to exploitation (favoring
/// high-fitness individuals) over time. Higher temperatures allow more randomness, and lower temperatures favor the best solutions.
/// </summary>
public sealed class BoltzmannSelection : ISelection
{
    private readonly double _temperature;
    private readonly SelectionWheel _wheel = new SelectionWheel();

    /// <summary>Selects parents with probabilities that follow the Boltzmann distribution of their fitness.</summary>
    /// <param name="temperature">The selection temperature. Must be a finite number greater than 0. Higher values give more randomness.</param>
    public BoltzmannSelection(double temperature)
    {
        if (temperature is <= 0 or double.NaN or double.PositiveInfinity)
            throw new ArgumentOutOfRangeException(nameof(temperature), temperature, "Must be a finite number greater than 0.");

        _temperature = temperature;
    }

    /// <inheritdoc />
    public void Process(StaticArray<Entity> population, List<int> parents, int maxParents, EvolutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(population);
        ArgumentNullException.ThrowIfNull(parents);

        int count = population.Count;

        //NaN fitness is ignored, as it has no weight
        double maxFitness = double.NaN;

        for (int i = 0; i < count; i++)
        {
            double fitness = context.Score(population[i]);
            if (double.IsNaN(maxFitness) || fitness > maxFitness)
                maxFitness = fitness;
        }

        _wheel.Reset(count);
        for (int i = 0; i < count; i++)
            _wheel.Add(GetWeight(context.Score(population[i]), maxFitness));

        for (int i = 0; i < maxParents; i++)
            parents.Add(_wheel.Spin(context.Random));
    }

    /// <summary>Gets the Boltzmann weight of a fitness. When the largest fitness is infinite, only the entities with that fitness get weight. NaN fitness gives no weight.</summary>
    private double GetWeight(double fitness, double maxFitness)
    {
        if (double.IsNaN(fitness))
            return 0;

        if (double.IsPositiveInfinity(maxFitness))
            return double.IsPositiveInfinity(fitness) ? 1 : 0;

        //Every fitness is negative infinity, so they are all equally likely
        if (double.IsNegativeInfinity(maxFitness))
            return 1;

        return Math.Exp((fitness - maxFitness) / _temperature);
    }
}