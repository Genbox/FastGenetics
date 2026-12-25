namespace Genbox.FastGenetics.Benchmarks;

[MemoryDiagnoser]
public class OptimizationBenchmarks
{
    [Params(32, 256)]
    public int PopulationSize { get; set; }

    [Benchmark]
    public double OneMax() => OptimizationProblems.OneMax(PopulationSize, CancellationToken.None);

    [Benchmark]
    public double Rastrigin() => OptimizationProblems.Rastrigin(PopulationSize, CancellationToken.None);

    [Benchmark]
    public double TravelingSalesman() => OptimizationProblems.TravelingSalesman(PopulationSize, CancellationToken.None);
}