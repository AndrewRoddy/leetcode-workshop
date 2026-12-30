using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[][] { [5, 0], [7, 0], [5, 2], [6, 1], [4, 4], [7, 1] }, test.ReconstructQueue([[7, 0], [4, 4], [7, 1], [5, 0], [6, 1], [5, 2]]));
        Assert.Equal(new int[][] { [4, 0], [5, 0], [2, 2], [3, 2], [1, 4], [6, 0] }, test.ReconstructQueue([[6, 0], [5, 0], [4, 0], [3, 2], [2, 2], [1, 4]]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[][] { [3, 0] }, test.ReconstructQueue([[3, 0]]));
        Assert.Equal(new int[][] { [5, 0], [5, 1], [5, 2] }, test.ReconstructQueue([[5, 1], [5, 2], [5, 0]])); // All the same height
        Assert.Equal(new int[][] { [1, 0], [2, 0] }, test.ReconstructQueue([[1, 0], [2, 0]]));
    }
}
