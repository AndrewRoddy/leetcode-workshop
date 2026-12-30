using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var map = new MyHashMap();
        map.Put(1, 1);
        map.Put(2, 2);
        Assert.Equal(1, map.Get(1));
        Assert.Equal(-1, map.Get(3));
        map.Put(2, 1);
        Assert.Equal(1, map.Get(2));
        map.Remove(2);
        Assert.Equal(-1, map.Get(2));
    }

    [Fact]
    public void Edges()
    {
        var map = new MyHashMap();
        map.Remove(5); // Removing a missing key does nothing
        map.Put(0, 0);
        Assert.Equal(0, map.Get(0));
        map.Put(1000000, 7);
        Assert.Equal(7, map.Get(1000000));
        Assert.Equal(0, map.Get(0));
    }

    [Fact]
    public void PossibleCollisions()
    {
        var map = new MyHashMap();
        map.Put(1, 10);
        map.Put(1001, 20);
        map.Put(10001, 30);
        map.Remove(1001);
        Assert.Equal(10, map.Get(1));
        Assert.Equal(-1, map.Get(1001));
        Assert.Equal(30, map.Get(10001));
    }
}
