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
}
