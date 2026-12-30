using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(11, test.MincostTickets([1, 4, 6, 7, 8, 20], [2, 7, 15]));
        Assert.Equal(17, test.MincostTickets([1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 30, 31], [2, 7, 15]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(2, test.MincostTickets([5], [2, 7, 15]));
        Assert.Equal(3, test.MincostTickets([5], [9, 3, 7])); // The 7-day pass is cheaper than the 1-day
        Assert.Equal(4, test.MincostTickets([1, 365], [2, 7, 15]));
    }
}
