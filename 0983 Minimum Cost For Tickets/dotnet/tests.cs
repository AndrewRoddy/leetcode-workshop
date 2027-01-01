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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(5, test.MincostTickets([1, 7], [5, 5, 99])); // 7 days covers the 1st to the 7th
        Assert.Equal(10, test.MincostTickets([1, 8], [5, 5, 99])); // But not the 8th
        Assert.Equal(9, test.MincostTickets([1, 30], [9, 9, 9]));
        Assert.Equal(18, test.MincostTickets([1, 31], [9, 9, 9]));
        Assert.Equal(4, test.MincostTickets([1, 2, 3], [5, 20, 4])); // The 30-day pass is the cheapest
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // Every day of the year. Twelve 30-day passes and one 7-day pass
        // Too slow without saving earlier answers
        int[] days = Enumerable.Range(0, 365).Select(i => i + 1).ToArray();
        Assert.Equal(187, test.MincostTickets(days, [2, 7, 15]));
    }
}
