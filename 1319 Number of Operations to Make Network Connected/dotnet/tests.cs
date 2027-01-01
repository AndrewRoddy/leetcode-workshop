using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(1, test.MakeConnected(4, [[0, 1], [0, 2], [1, 2]]));
        Assert.Equal(2, test.MakeConnected(6, [[0, 1], [0, 2], [0, 3], [1, 2], [1, 3]]));
        Assert.Equal(-1, test.MakeConnected(6, [[0, 1], [0, 2], [0, 3], [1, 2]]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.MakeConnected(2, [[0, 1]])); // Already connected
        Assert.Equal(0, test.MakeConnected(5, [[0, 1], [0, 2], [3, 4], [2, 3]]));
        Assert.Equal(-1, test.MakeConnected(3, [[0, 1]]));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(1, test.MakeConnected(6, [[0, 1], [0, 2], [3, 4], [3, 5], [4, 5]])); // The spare cable is in the second group
        Assert.Equal(-1, test.MakeConnected(5, [[0, 1], [0, 2], [1, 2]])); // One short
        Assert.Equal(1, test.MakeConnected(4, [[2, 3], [1, 2], [1, 3]])); // 0 has no cables
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 100,000 computers, the most LeetCode allows. All but the last are connected to the first
        // There are no spare cables
        int[][] connections = Enumerable.Range(0, 99998).Select(i => new int[] { 0, i + 1 }).ToArray();
        Assert.Equal(-1, test.MakeConnected(100000, connections));
    }

    [Fact]
    public void BiggestConnected()
    {
        var test = new Solution();
        int[][] connections = Enumerable.Range(0, 99999).Select(i => new int[] { 0, i + 1 }).ToArray();
        Assert.Equal(0, test.MakeConnected(100000, connections));
    }
}
