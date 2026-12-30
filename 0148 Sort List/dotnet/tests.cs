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
}
