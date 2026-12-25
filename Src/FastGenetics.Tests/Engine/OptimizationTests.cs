using static Genbox.FastGenetics.Benchmarks.OptimizationProblems;

namespace Genbox.FastGenetics.Tests.Engine;

public sealed class OptimizationTests
{
    [Fact]
    public void OneMax_WithPopulationOf256_FindsAllSixteenBits() => Assert.Equal(16, OneMax(256, TestContext.Current.CancellationToken));

    [Fact]
    public void Rastrigin_WithPopulationOf256_ApproachesZero() => Assert.InRange(Rastrigin(256, TestContext.Current.CancellationToken), 0, 0.01);

    [Fact]
    public void TravelingSalesman_WithCitiesOnCircle_FindsShortestTour() => Assert.Equal(24 * Math.Sin(Math.PI / 12), TravelingSalesman(128, TestContext.Current.CancellationToken), 10);
}