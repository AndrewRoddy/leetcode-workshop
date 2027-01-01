using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(7, test.MinPathSum([[1, 3, 1], [1, 5, 1], [4, 2, 1]]));
        Assert.Equal(12, test.MinPathSum([[1, 2, 3], [4, 5, 6]]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(5, test.MinPathSum([[5]]));
        Assert.Equal(6, test.MinPathSum([[1, 2, 3]])); // One row
        Assert.Equal(6, test.MinPathSum([[1], [2], [3]])); // One column
        Assert.Equal(5, test.MinPathSum([[1, 1, 9], [9, 1, 9], [9, 1, 1]]));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(6, test.MinPathSum([[1, 2, 1], [1, 9, 1], [1, 9, 1]])); // Down looks better at first
        Assert.Equal(0, test.MinPathSum([[0, 0], [0, 0]]));
        Assert.Equal(3, test.MinPathSum([[1, 2], [1, 1]]));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 200 by 200, the most LeetCode allows. Too slow without saving earlier answers
        int[][] grid = Enumerable.Range(0, 200).Select(_ => Enumerable.Repeat(1, 200).ToArray()).ToArray();
        Assert.Equal(399, test.MinPathSum(grid));
    }
}
