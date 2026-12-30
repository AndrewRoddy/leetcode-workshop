using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(test.LeafSimilar(Tree.Make([3, 5, 1, 6, 2, 9, 8, null, null, 7, 4]), Tree.Make([3, 5, 1, 6, 7, 4, 2, null, null, null, null, null, null, 9, 8])));
        Assert.False(test.LeafSimilar(Tree.Make([1, 2, 3]), Tree.Make([1, 3, 2])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.True(test.LeafSimilar(Tree.Make([1]), Tree.Make([1])));
        Assert.False(test.LeafSimilar(Tree.Make([1]), Tree.Make([2])));
        Assert.True(test.LeafSimilar(Tree.Make([1, 2]), Tree.Make([5, null, 2]))); // Different shapes, same leaf
        Assert.False(test.LeafSimilar(Tree.Make([1, 2, 3]), Tree.Make([1, 2]))); // One has an extra leaf
    }
}
