using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(6, test.MaximumScore(2, 4, 6));
        Assert.Equal(7, test.MaximumScore(4, 4, 6));
        Assert.Equal(8, test.MaximumScore(1, 8, 8));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.MaximumScore(1, 1, 1));
        Assert.Equal(2, test.MaximumScore(1, 1, 100)); // One huge pile
        Assert.Equal(2, test.MaximumScore(100, 1, 1));
        Assert.Equal(150000, test.MaximumScore(100000, 100000, 100000));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(8, test.MaximumScore(3, 5, 9));
        Assert.Equal(5, test.MaximumScore(5, 5, 1));
        Assert.Equal(4, test.MaximumScore(3, 3, 2));
        Assert.Equal(100000, test.MaximumScore(100000, 99999, 1));
    }
}
