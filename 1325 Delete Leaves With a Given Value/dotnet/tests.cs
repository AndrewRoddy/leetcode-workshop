using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int?[] { 1, null, 3, null, 4 }, Tree.Values(test.RemoveLeafNodes(Tree.Make([1, 2, 3, 2, null, 2, 4]), 2)));
        Assert.Equal(new int?[] { 1, 3, null, null, 2 }, Tree.Values(test.RemoveLeafNodes(Tree.Make([1, 3, 3, 3, 2]), 3)));
        Assert.Equal(new int?[] { 1 }, Tree.Values(test.RemoveLeafNodes(Tree.Make([1, 2, null, 2, null, 2]), 2)));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int?[] { }, Tree.Values(test.RemoveLeafNodes(Tree.Make([1, 1, 1]), 1))); // Everything is deleted
        Assert.Equal(new int?[] { 1, 2, 3 }, Tree.Values(test.RemoveLeafNodes(Tree.Make([1, 2, 3]), 1))); // The 1 isn't a leaf
        Assert.Equal(new int?[] { 5 }, Tree.Values(test.RemoveLeafNodes(Tree.Make([5]), 4)));
    }
}
