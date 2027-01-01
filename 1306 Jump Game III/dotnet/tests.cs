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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.True(test.CanReach([0, 1], 1));
        Assert.True(test.CanReach([1, 0, 1], 2)); // Has to go left
        Assert.True(test.CanReach([2, 3, 1, 1, 0], 0));
        Assert.False(test.CanReach([3, 3, 3, 3, 0, 3], 0));
    }

    [Fact]
    public void Big()
    {
        var test = new Solution();
        // A long walk to the 0 at the end
        int[] arr = Enumerable.Range(0, 1000).Select(i => i == 999 ? 0 : 1).ToArray();
        Assert.True(test.CanReach(arr, 0));
    }

    [Fact]
    public void BigNoWay()
    {
        var test = new Solution();
        // Steps of 2 never land on the last spot
        int[] arr = Enumerable.Range(0, 1000).Select(i => i == 999 ? 0 : 2).ToArray();
        Assert.False(test.CanReach(arr, 0));
    }
}
