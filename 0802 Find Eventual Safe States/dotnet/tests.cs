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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 2 }, test.EventualSafeNodes([[1], [1], []]));
        Assert.Equal(new int[] { 0, 1, 2, 3, 4 }, test.EventualSafeNodes([[], [0, 2, 3, 4], [3], [4], []]));
        Assert.Equal(new int[] { 1 }, test.EventualSafeNodes([[1, 2], [], [0]])); // One safe way out isn't enough
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 10,000 nodes, the most LeetCode allows. They form loops of 100
        int[][] graph = Enumerable.Range(0, 10000).Select(i => new int[] { i % 100 == 99 ? i - 99 : i + 1 }).ToArray();
        Assert.Equal(new int[] { }, test.EventualSafeNodes(graph));
    }

    [Fact]
    public void SelfLoop()
    {
        var test = new Solution();
        // Only the last node leads to itself, and everyone else leads to it
        int[][] graph = Enumerable.Range(0, 1000).Select(i => new int[] { i < 999 ? i + 1 : 999 }).ToArray();
        Assert.Equal(new int[] { }, test.EventualSafeNodes(graph));
    }
}
