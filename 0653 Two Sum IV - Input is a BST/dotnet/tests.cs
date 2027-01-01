using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(test.FindTarget(Tree.Make([5, 3, 6, 2, 4, null, 7]), 9));
        Assert.False(test.FindTarget(Tree.Make([5, 3, 6, 2, 4, null, 7]), 28));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.False(test.FindTarget(Tree.Make([1]), 2)); // Can't use the 1 twice
        Assert.True(test.FindTarget(Tree.Make([2, 1, 3]), 4));
        Assert.False(test.FindTarget(Tree.Make([2, 1, 3]), 6));
        Assert.True(test.FindTarget(Tree.Make([0, -2, 3]), 1));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.True(test.FindTarget(Tree.Make([5, 3, 8, 2, 4]), 6)); // Both are on the left side
        Assert.False(test.FindTarget(Tree.Make([5, 3, 8, 2, 4]), 16)); // Can't use the 8 twice
        Assert.True(test.FindTarget(Tree.Make([0, -3, 4, -5, -1]), -6));
    }

    [Fact]
    public void LongChain()
    {
        var test = new Solution();
        // 998 + 999 works, but there is only one 999
        var valuesList = new List<int?> { 0 };
        for (int i = 1; i < 1000; i++) valuesList.AddRange([null, i]);
        int?[] values = valuesList.ToArray();
        Assert.True(test.FindTarget(Tree.Make(values), 1997));
    }

    [Fact]
    public void LongChainNoMatch()
    {
        var test = new Solution();
        var valuesList = new List<int?> { 0 };
        for (int i = 1; i < 1000; i++) valuesList.AddRange([null, i]);
        int?[] values = valuesList.ToArray();
        Assert.False(test.FindTarget(Tree.Make(values), 1998));
    }
}
