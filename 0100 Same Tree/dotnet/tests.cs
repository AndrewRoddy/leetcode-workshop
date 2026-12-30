using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(test.IsSameTree(Tree.Make([1, 2, 3]), Tree.Make([1, 2, 3])));
        Assert.False(test.IsSameTree(Tree.Make([1, 2]), Tree.Make([1, null, 2])));
        Assert.False(test.IsSameTree(Tree.Make([1, 2, 1]), Tree.Make([1, 1, 2])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.True(test.IsSameTree(Tree.Make([]), Tree.Make([])));
        Assert.False(test.IsSameTree(Tree.Make([]), Tree.Make([0])));
        Assert.False(test.IsSameTree(Tree.Make([1]), Tree.Make([1, 2])));
        Assert.False(test.IsSameTree(Tree.Make([1, 2, 3, null, 4]), Tree.Make([1, 2, 3, null, 5]))); // Only the last node differs
    }
}
