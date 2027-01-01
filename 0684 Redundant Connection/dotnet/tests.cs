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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 3, 4 }, test.FindRedundantConnection([[1, 2], [1, 3], [1, 4], [3, 4], [4, 5]]));
        Assert.Equal(new int[] { 1, 3 }, test.FindRedundantConnection([[1, 4], [3, 4], [1, 3], [1, 2], [4, 5]]));
        Assert.Equal(new int[] { 1, 4 }, test.FindRedundantConnection([[2, 3], [2, 5], [1, 5], [2, 4], [1, 4]]));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 1000 nodes in one big loop, the most LeetCode allows
        int[][] edges = Enumerable.Range(0, 1000).Select(i => new int[] { i < 999 ? i + 1 : 1, i < 999 ? i + 2 : 1000 }).ToArray();
        Assert.Equal(new int[] { 1, 1000 }, test.FindRedundantConnection(edges));
    }
}
