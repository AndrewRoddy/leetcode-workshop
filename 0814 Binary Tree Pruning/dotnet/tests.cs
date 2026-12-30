using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int?[] { 1, null, 0, null, 1 }, Tree.Values(test.PruneTree(Tree.Make([1, null, 0, 0, 1]))));
        Assert.Equal(new int?[] { 1, null, 1, null, 1 }, Tree.Values(test.PruneTree(Tree.Make([1, 0, 1, 0, 0, 0, 1]))));
        Assert.Equal(new int?[] { 1, 1, 0, 1, 1, null, 1 }, Tree.Values(test.PruneTree(Tree.Make([1, 1, 0, 1, 1, 0, 1, 0]))));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int?[] { }, Tree.Values(test.PruneTree(Tree.Make([0])))); // Nothing is left
        Assert.Equal(new int?[] { }, Tree.Values(test.PruneTree(Tree.Make([0, 0, 0]))));
        Assert.Equal(new int?[] { 1 }, Tree.Values(test.PruneTree(Tree.Make([1]))));
        Assert.Equal(new int?[] { 0, null, 1 }, Tree.Values(test.PruneTree(Tree.Make([0, null, 1]))));
    }
}
