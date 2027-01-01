using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(8, test.MaxProfit([1, 3, 2, 8, 4, 9], 2));
        Assert.Equal(6, test.MaxProfit([1, 3, 7, 5, 10, 3], 3));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.MaxProfit([5], 1));
        Assert.Equal(0, test.MaxProfit([9, 5, 1], 0)); // Only goes down
        Assert.Equal(0, test.MaxProfit([1, 3], 5)); // The fee costs too much
        Assert.Equal(2, test.MaxProfit([1, 2, 1, 2], 0));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(6, test.MaxProfit([1, 5, 4, 9], 2)); // Better to keep it than to pay the fee twice
        Assert.Equal(13, test.MaxProfit([1, 4, 6, 2, 8, 3, 10, 14], 3));
        Assert.Equal(4, test.MaxProfit([2, 1, 4, 4, 2, 3, 2, 5, 1, 2], 1));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 50,000 prices, the most LeetCode allows. 25,000 trades make 49,997 each
        int[] prices = Enumerable.Range(0, 50000).Select(i => i % 2 == 0 ? 1 : 49999).ToArray();
        Assert.Equal(1249925000, test.MaxProfit(prices, 1));
    }

    [Fact]
    public void BiggestClimbing()
    {
        var test = new Solution();
        // One trade, from the first day to the last
        int[] prices = Enumerable.Range(0, 49999).Select(i => i + 1).ToArray();
        Assert.Equal(49989, test.MaxProfit(prices, 9));
    }
}
