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
}
