using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(28, test.UniquePaths(3, 7));
        Assert.Equal(3, test.UniquePaths(3, 2));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.UniquePaths(1, 1));
        Assert.Equal(1, test.UniquePaths(1, 100)); // One row
        Assert.Equal(48620, test.UniquePaths(10, 10));
        Assert.Equal(155117520, test.UniquePaths(16, 16)); // Too slow without saving earlier answers
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(1, test.UniquePaths(100, 1)); // One column
        Assert.Equal(2, test.UniquePaths(2, 2));
        Assert.Equal(28, test.UniquePaths(7, 3));
        Assert.Equal(193536720, test.UniquePaths(23, 12));
        Assert.Equal(1916797311, test.UniquePaths(51, 9)); // Close to the limit of 32 bits
    }
}
