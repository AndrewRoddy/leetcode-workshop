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
}
