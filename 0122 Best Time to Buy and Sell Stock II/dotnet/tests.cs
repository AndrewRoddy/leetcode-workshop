using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(7, test.MaxProfit([7, 1, 5, 3, 6, 4]));
        Assert.Equal(4, test.MaxProfit([1, 2, 3, 4, 5]));
        Assert.Equal(0, test.MaxProfit([7, 6, 4, 3, 1]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.MaxProfit([5]));
        Assert.Equal(0, test.MaxProfit([3, 3, 3]));
        Assert.Equal(16, test.MaxProfit([1, 9, 1, 9]));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(2, test.MaxProfit([2, 1, 2, 0, 1]));
        Assert.Equal(8, test.MaxProfit([3, 3, 5, 0, 0, 3, 1, 4]));
        Assert.Equal(10, test.MaxProfit([1, 5, 2, 8])); // Selling in between makes more
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 30,000 prices, the most LeetCode allows
        int[] prices = Enumerable.Range(0, 30000).Select(i => i % 2 == 0 ? 0 : 10000).ToArray();
        Assert.Equal(150000000, test.MaxProfit(prices));
    }

    [Fact]
    public void BiggestClimbing()
    {
        var test = new Solution();
        // Goes up by 1 every three days
        int[] prices = Enumerable.Range(0, 30000).Select(i => i / 3).ToArray();
        Assert.Equal(9999, test.MaxProfit(prices));
    }
}
