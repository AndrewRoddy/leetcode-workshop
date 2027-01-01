using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(1, test.KthSmallest(Tree.Make([3, 1, 4, null, 2]), 1));
        Assert.Equal(3, test.KthSmallest(Tree.Make([5, 3, 6, 2, 4, null, null, 1]), 3));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(7, test.KthSmallest(Tree.Make([7]), 1));
        Assert.Equal(6, test.KthSmallest(Tree.Make([5, 3, 6, 2, 4, null, null, 1]), 6)); // The largest
        Assert.Equal(2, test.KthSmallest(Tree.Make([1, null, 2, null, 3]), 2));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(4, test.KthSmallest(Tree.Make([5, 3, 6, 2, 4, null, null, 1]), 4));
        Assert.Equal(1, test.KthSmallest(Tree.Make([2, 1, 3]), 1));
        Assert.Equal(3, test.KthSmallest(Tree.Make([2, 1, 3]), 3));
    }

    [Fact]
    public void LongChain()
    {
        var test = new Solution();
        var valuesList = new List<int?> { 0 };
        for (int i = 1; i < 1000; i++) valuesList.AddRange([null, i]);
        int?[] values = valuesList.ToArray();
        Assert.Equal(999, test.KthSmallest(Tree.Make(values), 1000));
    }

    [Fact]
    public void LongChainLeft()
    {
        var test = new Solution();
        var valuesList = new List<int?> { 999 };
        for (int i = 1; i < 1000; i++) valuesList.AddRange([999 - i, null]);
        int?[] values = valuesList.ToArray();
        Assert.Equal(0, test.KthSmallest(Tree.Make(values), 1));
    }
}
