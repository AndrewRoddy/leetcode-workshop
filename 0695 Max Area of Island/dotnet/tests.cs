using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(3, test.MaxAreaOfIsland([[1, 1, 0], [0, 1, 0], [0, 0, 1]]));
        Assert.Equal(0, test.MaxAreaOfIsland([[0, 0, 0, 0, 0, 0, 0, 0]]));
    }

    [Fact]
    public void LeetcodeExample()
    {
        var test = new Solution();
        Assert.Equal(6, test.MaxAreaOfIsland([[0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0], [0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0], [0, 1, 1, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0], [0, 1, 0, 0, 1, 1, 0, 0, 1, 0, 1, 0, 0], [0, 1, 0, 0, 1, 1, 0, 0, 1, 1, 1, 0, 0], [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0], [0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0], [0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0]]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.MaxAreaOfIsland([[1]]));
        Assert.Equal(4, test.MaxAreaOfIsland([[1, 1], [1, 1]]));
        Assert.Equal(8, test.MaxAreaOfIsland([[1, 1, 1], [1, 0, 1], [1, 1, 1]])); // A ring
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(1, test.MaxAreaOfIsland([[1, 0], [0, 1]])); // Corners don't count
        Assert.Equal(3, test.MaxAreaOfIsland([[1, 1, 0, 1, 1, 1]])); // The biggest isn't first
        Assert.Equal(5, test.MaxAreaOfIsland([[1, 0, 1], [1, 1, 1]]));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 50 by 50, the most LeetCode allows. All one island
        int[][] grid = Enumerable.Range(0, 50).Select(_ => Enumerable.Repeat(1, 50).ToArray()).ToArray();
        Assert.Equal(2500, test.MaxAreaOfIsland(grid));
    }

    [Fact]
    public void Checkerboard()
    {
        var test = new Solution();
        // No island is bigger than one square
        int[][] grid = Enumerable.Range(0, 50).Select(row => Enumerable.Range(0, 50).Select(column => (row + column) % 2).ToArray()).ToArray();
        Assert.Equal(1, test.MaxAreaOfIsland(grid));
    }
}
