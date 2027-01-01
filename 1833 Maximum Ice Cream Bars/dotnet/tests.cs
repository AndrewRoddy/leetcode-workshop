using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(4, test.MaxIceCream([1, 3, 2, 4, 1], 7));
        Assert.Equal(0, test.MaxIceCream([10, 6, 8, 7, 7, 8], 5));
        Assert.Equal(6, test.MaxIceCream([1, 6, 3, 1, 2, 5], 20));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.MaxIceCream([5], 5));
        Assert.Equal(1, test.MaxIceCream([5, 1], 5));
        Assert.Equal(2, test.MaxIceCream([100000, 100000, 100000], 250000));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(2, test.MaxIceCream([3, 3, 3], 8));
        Assert.Equal(4, test.MaxIceCream([1, 1, 1, 1], 10)); // Coins left over
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 100,000 bars, the most LeetCode allows, from most to least expensive
        // 1 + 2 + ... + 14141 is exactly 99991011
        int[] costs = Enumerable.Range(0, 100000).Select(i => 100000 - i).ToArray();
        Assert.Equal(14141, test.MaxIceCream(costs, 99991011));
    }

    [Fact]
    public void OneCoinShort()
    {
        var test = new Solution();
        int[] costs = Enumerable.Range(0, 100000).Select(i => 100000 - i).ToArray();
        Assert.Equal(14140, test.MaxIceCream(costs, 99991010));
    }
}
