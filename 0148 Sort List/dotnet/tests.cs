using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 1, 2, 3, 4 }, Linked.Values(test.SortList(Linked.Make([4, 2, 1, 3]))));
        Assert.Equal(new int[] { -1, 0, 3, 4, 5 }, Linked.Values(test.SortList(Linked.Make([-1, 5, 3, 4, 0]))));
        Assert.Equal(new int[] { }, Linked.Values(test.SortList(Linked.Make([]))));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 1 }, Linked.Values(test.SortList(Linked.Make([1]))));
        Assert.Equal(new int[] { 1, 2 }, Linked.Values(test.SortList(Linked.Make([2, 1]))));
        Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, Linked.Values(test.SortList(Linked.Make([3, 1, 3, 1, 2])))); // Repeats
        Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, Linked.Values(test.SortList(Linked.Make([5, 4, 3, 2, 1]))));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { -2, -1, 0, 0 }, Linked.Values(test.SortList(Linked.Make([0, -1, 0, -2]))));
        Assert.Equal(new int[] { 1, 2, 3 }, Linked.Values(test.SortList(Linked.Make([1, 2, 3])))); // Already sorted
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 50,000 nodes, the most LeetCode allows, in the opposite order
        // Comparing every pair takes over a billion steps
        int[] values = Enumerable.Range(0, 50000).Select(i => 50000 - i).ToArray();
        int[] expected = Enumerable.Range(0, 50000).Select(i => i + 1).ToArray();
        Assert.Equal(expected, Linked.Values(test.SortList(Linked.Make(values))));
    }

    [Fact]
    public void BiggestRepeats()
    {
        var test = new Solution();
        // Only five different numbers
        int[] values = Enumerable.Range(0, 50000).Select(i => i % 5).ToArray();
        int[] expected = Enumerable.Range(0, 50000).Select(i => i / 10000).ToArray();
        Assert.Equal(expected, Linked.Values(test.SortList(Linked.Make(values))));
    }
}
