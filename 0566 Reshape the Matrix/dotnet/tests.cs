using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[][] { [1, 2, 3, 4] }, test.MatrixReshape([[1, 2], [3, 4]], 1, 4));
        Assert.Equal(new int[][] { [1, 2], [3, 4] }, test.MatrixReshape([[1, 2], [3, 4]], 2, 4));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[][] { [1], [2], [3], [4] }, test.MatrixReshape([[1, 2], [3, 4]], 4, 1));
        Assert.Equal(new int[][] { [1, 2], [3, 4], [5, 6] }, test.MatrixReshape([[1, 2, 3], [4, 5, 6]], 3, 2));
        Assert.Equal(new int[][] { [7] }, test.MatrixReshape([[7]], 1, 1));
        Assert.Equal(new int[][] { [1, 2, 3] }, test.MatrixReshape([[1, 2, 3]], 1, 2)); // Too many numbers
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int[][] { [1, 2], [3, 4] }, test.MatrixReshape([[1, 2], [3, 4]], 3, 1)); // Too few spots
        Assert.Equal(new int[][] { [1, 2, 3], [4, 5, 6] }, test.MatrixReshape([[1, 2], [3, 4], [5, 6]], 2, 3));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 100 by 100, the most LeetCode allows
        int[][] mat = Enumerable.Range(0, 100).Select(row => Enumerable.Range(0, 100).Select(column => (row * 100 + column) % 1000).ToArray()).ToArray();
        int[][] expected = Enumerable.Range(0, 50).Select(row => Enumerable.Range(0, 200).Select(column => (row * 200 + column) % 1000).ToArray()).ToArray();
        Assert.Equal(expected, test.MatrixReshape(mat, 50, 200));
    }
}
