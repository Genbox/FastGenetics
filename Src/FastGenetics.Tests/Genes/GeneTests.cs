using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;
using Genbox.FastGenetics.Tests.Code;

namespace Genbox.FastGenetics.Tests.Genes;

public sealed class GeneTests
{
    [Fact]
    public void Clone_WithIntOutsideRange_KeepsValue()
    {
        IntGene gene = new IntGene("A", 0, 0, 3) { Value = 5 };

        Assert.Equal(5, ((IntGene)gene.Clone()).Value);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 0)]
    public void Constructor_WithIntMaxNotAboveMin_Throws(int lower, int upper) => Assert.Throws<ArgumentOutOfRangeException>("max", () => new IntGene("A", lower, lower, upper));

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public void Constructor_WithIntValueOutsideRange_Throws(int initial) => Assert.Throws<ArgumentOutOfRangeException>("value", () => new IntGene("A", initial, 0, 3));

    [Theory]
    [InlineData(1, 1, 1)]
    [InlineData(0, 1, -1)]
    [InlineData(2, 0, 1)]
    [InlineData(-1, 0, 1)]
    [InlineData(double.NaN, 0, 1)]
    [InlineData(0, double.NaN, 1)]
    [InlineData(0, 0, double.NaN)]
    [InlineData(0, double.NegativeInfinity, 1)]
    [InlineData(0, 0, double.PositiveInfinity)]
    public void Constructor_WithInvalidRealBoundsOrValue_Throws(double value, double min, double max) => Assert.Throws<ArgumentOutOfRangeException>(() => new DoubleGene("d", value, min, max));

    [Fact]
    public void Constructor_WithZeroLogMinimum_Throws() => Assert.ThrowsAny<ArgumentException>(() => new LogGene("x", 0.5, 0, 1));

    [Fact]
    public void ForceMutate_WithExtremeDraws_StaysInRangeAndKeepsSourceGenes()
    {
        DoubleGene d = new DoubleGene("d", 0, double.MinValue, double.MaxValue);
        DoubleGene f = new DoubleGene("f", 0, -2, 2);
        BoolGene b = new BoolGene("b", false);
        Entity entity = new Entity([d, f, b]);
        entity.ForceMutate(MinRandom.Instance);
        Assert.Equal(double.MinValue, ((DoubleGene)entity.Genes[0]).Value);
        Assert.Equal(-2, ((DoubleGene)entity.Genes[1]).Value);
        Assert.False(((BoolGene)entity.Genes[2]).Value);
        entity.ForceMutate(MaxRandom.Instance);
        Assert.InRange(((DoubleGene)entity.Genes[0]).Value, 1, double.MaxValue);
        Assert.InRange(((DoubleGene)entity.Genes[1]).Value, 1, 2);
        Assert.True(((BoolGene)entity.Genes[2]).Value);
        Assert.Equal(0, d.Value);
        Assert.Equal(0, f.Value);
        Assert.False(b.Value);
    }
}