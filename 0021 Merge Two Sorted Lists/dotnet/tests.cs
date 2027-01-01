using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 1, 1, 2, 3, 4, 4 }, Linked.Values(test.MergeTwoLists(Linked.Make([1, 2, 4]), Linked.Make([1, 3, 4]))));
        Assert.Equal(new int[] { }, Linked.Values(test.MergeTwoLists(Linked.Make([]), Linked.Make([]))));
        Assert.Equal(new int[] { 0 }, Linked.Values(test.MergeTwoLists(Linked.Make([]), Linked.Make([0]))));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 5 }, Linked.Values(test.MergeTwoLists(Linked.Make([5]), Linked.Make([]))));
        Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, Linked.Values(test.MergeTwoLists(Linked.Make([1, 2, 3]), Linked.Make([4, 5, 6]))));
        Assert.Equal(new int[] { -3, 1, 4, 5 }, Linked.Values(test.MergeTwoLists(Linked.Make([4, 5]), Linked.Make([-3, 1]))));
        Assert.Equal(new int[] { 2, 2, 2 }, Linked.Values(test.MergeTwoLists(Linked.Make([2, 2]), Linked.Make([2]))));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { -5, 1, 2, 4 }, Linked.Values(test.MergeTwoLists(Linked.Make([-5]), Linked.Make([1, 2, 4]))));
        Assert.Equal(new int[] { 1, 1, 2, 3, 5 }, Linked.Values(test.MergeTwoLists(Linked.Make([1, 1, 5]), Linked.Make([2, 3]))));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 50 nodes each, the most LeetCode allows. They take turns
        int[] values1 = Enumerable.Range(0, 50).Select(i => i * 2 - 50).ToArray();
        int[] values2 = Enumerable.Range(0, 50).Select(i => i * 2 - 49).ToArray();
        int[] expected = Enumerable.Range(0, 100).Select(i => i - 50).ToArray();
        Assert.Equal(expected, Linked.Values(test.MergeTwoLists(Linked.Make(values1), Linked.Make(values2))));
    }
}
