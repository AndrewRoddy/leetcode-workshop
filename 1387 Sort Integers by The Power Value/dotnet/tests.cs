using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(13, test.GetKth(12, 15, 2));
        Assert.Equal(7, test.GetKth(7, 11, 4));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.GetKth(1, 1, 1));
        Assert.Equal(13, test.GetKth(10, 20, 5));
        Assert.Equal(570, test.GetKth(1, 1000, 777));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(5, test.GetKth(5, 5, 1));
        Assert.Equal(1, test.GetKth(1, 1000, 1));
        Assert.Equal(871, test.GetKth(1, 1000, 1000)); // The highest power
        Assert.Equal(8, test.GetKth(7, 8, 1));
        Assert.Equal(12, test.GetKth(12, 13, 1)); // A tie, so the smaller number goes first
    }
}
