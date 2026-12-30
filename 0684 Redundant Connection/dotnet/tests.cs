using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 2, 3 }, test.FindRedundantConnection([[1, 2], [1, 3], [2, 3]]));
        Assert.Equal(new int[] { 1, 4 }, test.FindRedundantConnection([[1, 2], [2, 3], [3, 4], [1, 4], [1, 5]]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 2, 5 }, test.FindRedundantConnection([[3, 4], [1, 2], [2, 4], [3, 5], [2, 5]]));
        Assert.Equal(new int[] { 1, 3 }, test.FindRedundantConnection([[2, 3], [1, 2], [1, 3], [3, 4], [4, 5]])); // The loop isn't at the end
    }
}
