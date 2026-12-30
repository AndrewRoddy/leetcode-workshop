using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(1, test.ClosedIsland([[0, 0, 1, 0, 0], [0, 1, 0, 1, 0], [0, 1, 1, 1, 0]]));
        Assert.Equal(2, test.ClosedIsland([[1, 1, 1, 1, 1, 1, 1], [1, 0, 0, 0, 0, 0, 1], [1, 0, 1, 1, 1, 0, 1], [1, 0, 1, 0, 1, 0, 1], [1, 0, 1, 1, 1, 0, 1], [1, 0, 0, 0, 0, 0, 1], [1, 1, 1, 1, 1, 1, 1]]));
    }

    [Fact]
    public void LeetcodeExample()
    {
        var test = new Solution();
        Assert.Equal(2, test.ClosedIsland([[1, 1, 1, 1, 1, 1, 1, 0], [1, 0, 0, 0, 0, 1, 1, 0], [1, 0, 1, 0, 1, 1, 1, 0], [1, 0, 0, 0, 0, 1, 0, 1], [1, 1, 1, 1, 1, 1, 1, 0]]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.ClosedIsland([[0]])); // On the edge
        Assert.Equal(1, test.ClosedIsland([[1, 1, 1], [1, 0, 1], [1, 1, 1]]));
        Assert.Equal(0, test.ClosedIsland([[1, 1, 1], [1, 0, 0], [1, 1, 1]]));
    }
}
