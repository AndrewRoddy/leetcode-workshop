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

    [Fact]
    public void Biggest()
    {
        // 3000 keys, spread over the whole range. Then half of them are removed
        var map = new MyHashMap();
        for (int i = 0; i < 3000; i++) map.Put(i * 331, i);
        for (int i = 0; i < 3000; i += 2) map.Remove(i * 331);
        for (int i = 0; i < 3000; i++) Assert.Equal(i % 2 == 0 ? -1 : i, map.Get(i * 331));
    }

    [Fact]
    public void PutBack()
    {
        var map = new MyHashMap();
        map.Put(3, 4);
        map.Remove(3);
        map.Put(3, 5);
        Assert.Equal(5, map.Get(3));
        map.Put(3, 0);
        Assert.Equal(0, map.Get(3)); // A 0 isn't the same as missing
    }
}
