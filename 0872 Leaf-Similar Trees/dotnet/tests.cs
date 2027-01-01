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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.False(test.LeafSimilar(Tree.Make([3, 1, 12]), Tree.Make([3, 11, 2]))); // 1, 12 and 11, 2 look the same when joined together
        Assert.True(test.LeafSimilar(Tree.Make([1, 2, 3, 4, 5]), Tree.Make([1, 4, 2, null, null, 5, 3])));
    }

    [Fact]
    public void Big()
    {
        var test = new Solution();
        // Full trees of 127 nodes, where only the last leaf is different
        int?[] values1 = Enumerable.Range(0, 127).Select(i => (int?)i).ToArray();
        int?[] values2 = Enumerable.Range(0, 127).Select(i => (int?)(i < 126 ? i : 0)).ToArray();
        Assert.False(test.LeafSimilar(Tree.Make(values1), Tree.Make(values2)));
    }
}
