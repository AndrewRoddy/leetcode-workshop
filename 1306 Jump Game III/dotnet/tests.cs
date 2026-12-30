using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(test.CanReach([4, 2, 3, 0, 3, 1, 2], 5));
        Assert.True(test.CanReach([4, 2, 3, 0, 3, 1, 2], 0));
        Assert.False(test.CanReach([3, 0, 2, 1, 2], 2));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.True(test.CanReach([0], 0));
        Assert.False(test.CanReach([1, 1, 1, 1], 0)); // No zeros
        Assert.True(test.CanReach([2, 1, 1, 0], 0));
    }
}
