using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 2, 4, 5, 6 }, test.EventualSafeNodes([[1, 2], [2, 3], [5], [0], [5], [], []]));
        Assert.Equal(new int[] { 4 }, test.EventualSafeNodes([[1, 2, 3, 4], [1, 2], [3, 4], [0, 4], []]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 0 }, test.EventualSafeNodes([[]]));
        Assert.Equal(new int[] { }, test.EventualSafeNodes([[0]])); // Leads to itself
        Assert.Equal(new int[] { 0, 1, 2 }, test.EventualSafeNodes([[1], [2], []]));
        Assert.Equal(new int[] { }, test.EventualSafeNodes([[1], [0], [0]])); // 2 leads into a loop
    }
}
