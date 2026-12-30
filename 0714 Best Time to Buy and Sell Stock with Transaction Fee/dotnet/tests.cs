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
}
