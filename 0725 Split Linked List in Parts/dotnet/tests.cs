using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[][] { [1], [2], [3], [], [] }, test.SplitListToParts(Linked.Make([1, 2, 3]), 5).Select(Linked.Values));
        Assert.Equal(new int[][] { [1, 2, 3, 4], [5, 6, 7], [8, 9, 10] }, test.SplitListToParts(Linked.Make([1, 2, 3, 4, 5, 6, 7, 8, 9, 10]), 3).Select(Linked.Values));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[][] { [], [] }, test.SplitListToParts(Linked.Make([]), 2).Select(Linked.Values));
        Assert.Equal(new int[][] { [1, 2, 3] }, test.SplitListToParts(Linked.Make([1, 2, 3]), 1).Select(Linked.Values));
        Assert.Equal(new int[][] { [1, 2], [3, 4] }, test.SplitListToParts(Linked.Make([1, 2, 3, 4]), 2).Select(Linked.Values));
        Assert.Equal(new int[][] { [1, 2], [3, 4], [5] }, test.SplitListToParts(Linked.Make([1, 2, 3, 4, 5]), 3).Select(Linked.Values));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int[][] { [5], [5] }, test.SplitListToParts(Linked.Make([5, 5]), 2).Select(Linked.Values));
        Assert.Equal(new int[][] { [1, 2, 3], [4, 5], [6, 7] }, test.SplitListToParts(Linked.Make([1, 2, 3, 4, 5, 6, 7]), 3).Select(Linked.Values));
        Assert.Equal(new int[][] { [0, 1, 2], [3, 4, 5], [6, 7] }, test.SplitListToParts(Linked.Make([0, 1, 2, 3, 4, 5, 6, 7]), 3).Select(Linked.Values));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 1000 nodes in 50 parts, the most LeetCode allows
        int[] values = Enumerable.Range(0, 1000).ToArray();
        int[][] expected = Enumerable.Range(0, 50).Select(row => Enumerable.Range(0, 20).Select(column => row * 20 + column).ToArray()).ToArray();
        Assert.Equal(expected, test.SplitListToParts(Linked.Make(values), 50).Select(Linked.Values));
    }
}
