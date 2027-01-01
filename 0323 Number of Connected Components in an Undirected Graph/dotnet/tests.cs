using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(2, test.CountComponents(5, [[0, 1], [1, 2], [3, 4]]));
        Assert.Equal(1, test.CountComponents(5, [[0, 1], [1, 2], [2, 3], [3, 4]]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(3, test.CountComponents(4, [[2, 3]]));
        Assert.Equal(1, test.CountComponents(3, [[0, 1], [0, 2], [1, 2]])); // A loop
        Assert.Equal(1, test.CountComponents(4, [[0, 1], [2, 3], [1, 2]])); // The last edge joins two groups
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(3, test.CountComponents(6, [[0, 1], [2, 3], [4, 5]]));
        Assert.Equal(2, test.CountComponents(5, [[0, 4], [1, 2], [2, 4]])); // 3 is on its own
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 2000 nodes, the most LeetCode allows, in pairs
        int[][] edges = Enumerable.Range(0, 1000).Select(i => new int[] { i * 2, i * 2 + 1 }).ToArray();
        Assert.Equal(1000, test.CountComponents(2000, edges));
    }

    [Fact]
    public void LongLine()
    {
        var test = new Solution();
        int[][] edges = Enumerable.Range(0, 999).Select(i => new int[] { i, i + 1 }).ToArray();
        Assert.Equal(1, test.CountComponents(1000, edges));
    }
}
