using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(13, test.KthSmallest([[1, 5, 9], [10, 11, 13], [12, 13, 15]], 8));
        Assert.Equal(-5, test.KthSmallest([[-5]], 1));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.KthSmallest([[1, 2], [1, 3]], 2)); // A repeat
        Assert.Equal(3, test.KthSmallest([[1, 2], [1, 3]], 4)); // The largest
        Assert.Equal(1, test.KthSmallest([[-9, -4, 0], [-7, 2, 5], [1, 3, 8]], 5));
    }
}
