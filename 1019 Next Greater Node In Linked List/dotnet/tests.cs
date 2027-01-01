using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 5, 5, 0 }, test.NextLargerNodes(Linked.Make([2, 1, 5])));
        Assert.Equal(new int[] { 7, 0, 5, 5, 0 }, test.NextLargerNodes(Linked.Make([2, 7, 4, 3, 5])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 0 }, test.NextLargerNodes(Linked.Make([1])));
        Assert.Equal(new int[] { 0, 0, 0 }, test.NextLargerNodes(Linked.Make([3, 3, 3]))); // Equal is not larger
        Assert.Equal(new int[] { 2, 3, 0 }, test.NextLargerNodes(Linked.Make([1, 2, 3])));
        Assert.Equal(new int[] { 0, 0, 0 }, test.NextLargerNodes(Linked.Make([3, 2, 1])));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 7, 9, 9, 9, 0, 5, 0, 0 }, test.NextLargerNodes(Linked.Make([1, 7, 5, 1, 9, 2, 5, 1])));
        Assert.Equal(new int[] { 6, 3, 6, 0 }, test.NextLargerNodes(Linked.Make([5, 1, 3, 6]))); // The 3 isn't bigger than the 5
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 10,000 nodes, the most LeetCode allows. Only the last one is bigger than the rest
        int[] values = Enumerable.Range(0, 10000).Select(i => i == 9999 ? 20000 : 10000 - i).ToArray();
        int[] expected = Enumerable.Range(0, 10000).Select(i => i == 9999 ? 0 : 20000).ToArray();
        Assert.Equal(expected, test.NextLargerNodes(Linked.Make(values)));
    }
}
