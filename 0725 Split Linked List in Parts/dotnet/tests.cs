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
}
