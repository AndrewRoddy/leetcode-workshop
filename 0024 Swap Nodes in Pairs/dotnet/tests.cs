using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 2, 1, 4, 3 }, Linked.Values(test.SwapPairs(Linked.Make([1, 2, 3, 4]))));
        Assert.Equal(new int[] { }, Linked.Values(test.SwapPairs(Linked.Make([]))));
        Assert.Equal(new int[] { 1 }, Linked.Values(test.SwapPairs(Linked.Make([1]))));
        Assert.Equal(new int[] { 2, 1, 3 }, Linked.Values(test.SwapPairs(Linked.Make([1, 2, 3]))));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 2, 1 }, Linked.Values(test.SwapPairs(Linked.Make([1, 2]))));
        Assert.Equal(new int[] { 5, 5, 7, 6, 9, 8 }, Linked.Values(test.SwapPairs(Linked.Make([5, 5, 6, 7, 8, 9]))));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 2, 1, 4, 3, 5 }, Linked.Values(test.SwapPairs(Linked.Make([1, 2, 3, 4, 5]))));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 100 nodes, the most LeetCode allows
        int[] values = Enumerable.Range(0, 100).ToArray();
        int[] expected = Enumerable.Range(0, 100).Select(i => i % 2 == 0 ? i + 1 : i - 1).ToArray();
        Assert.Equal(expected, Linked.Values(test.SwapPairs(Linked.Make(values))));
    }
}
