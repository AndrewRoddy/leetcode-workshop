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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(2, test.ClosedIsland([[1, 1, 1, 1], [1, 0, 1, 1], [1, 1, 0, 1], [1, 1, 1, 1]])); // Corners don't count
        Assert.Equal(0, test.ClosedIsland([[1, 1, 1], [1, 1, 1]]));
        Assert.Equal(0, test.ClosedIsland([[1, 1, 1, 1], [1, 0, 0, 1], [1, 1, 0, 1], [1, 1, 0, 1]])); // Reaches the edge further down
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 100 by 100, the most LeetCode allows. A checkerboard, where the ones on the edge don't count
        int[][] grid = Enumerable.Range(0, 100).Select(row => Enumerable.Range(0, 100).Select(column => (row + column) % 2).ToArray()).ToArray();
        Assert.Equal(4802, test.ClosedIsland(grid));
    }
}
