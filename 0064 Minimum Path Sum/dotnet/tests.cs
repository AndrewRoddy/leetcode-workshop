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
}
