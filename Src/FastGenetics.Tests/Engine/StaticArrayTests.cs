using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Tests.Engine;

public class StaticArrayTests
{
    [Fact]
    public void Add_WhenFull_ThrowsAndKeepsCount()
    {
        StaticArray<Entity> array = new StaticArray<Entity>(1) { new Entity([]) { Fitness = 1 } };

        Assert.Throws<InvalidOperationException>(() => array.Add(new Entity([])));
        Assert.Equal(1, array.Count);
        Assert.Equal([1], array.Select(static entity => entity.Fitness));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void Indexer_WithIndexOutsideCount_Throws(int index)
    {
        StaticArray<Entity> array = new StaticArray<Entity>(4) { new Entity([]) };

        Assert.Throws<ArgumentOutOfRangeException>(() => array[index]);
    }
}