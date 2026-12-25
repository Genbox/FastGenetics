using BenchmarkDotNet.Order;
using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Misc;
using Genbox.FastGenetics.Selection;

namespace Genbox.FastGenetics.Benchmarks;

[MemoryDiagnoser, Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class SelectionBenchmarks
{
    private readonly EvolutionContext _context = new EvolutionContext(new DefaultRandom(42));
    private ISelection _boltzmann = null!;
    private ISelection _elite = null!;
    private List<int> _parents = null!;
    private StaticArray<Entity> _population = null!;
    private ISelection _rank = null!;
    private ISelection _roulette = null!;
    private ISelection _sus = null!;
    private ISelection _tournament = null!;

    [Params(32, 256, 4096)]
    public int PopulationSize { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _population = new StaticArray<Entity>(PopulationSize);
        _parents = new List<int>(PopulationSize);
        Random rand = new Random(42);

        for (int i = 0; i < PopulationSize; i++)
            _population.Add(new Entity([]) { Fitness = rand.NextDouble() });

        _boltzmann = new BoltzmannSelection(10);
        _elite = new EliteSelection(0.5);
        _rank = new RankSelection();
        _roulette = new RouletteWheelSelection();
        _sus = new StochasticUniversalSamplingSelection();
        _tournament = new TournamentSelection(2);
    }

    // Operators and output buffers are reused across generations by the engine.
    private void Select(ISelection selection)
    {
        _parents.Clear();
        selection.Process(_population, _parents, PopulationSize, _context);
    }

    [Benchmark]
    public void BoltzmannSelection() => Select(_boltzmann);

    [Benchmark]
    public void EliteSelection() => Select(_elite);

    [Benchmark]
    public void RankSelection() => Select(_rank);

    [Benchmark]
    public void RouletteWheelSelection() => Select(_roulette);

    [Benchmark]
    public void StochasticUniversalSamplingSelection() => Select(_sus);

    [Benchmark]
    public void TournamentSelection() => Select(_tournament);
}