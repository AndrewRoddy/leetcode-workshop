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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int?[] { 1 }, Tree.Values(test.RemoveLeafNodes(Tree.Make([1, 2, 2, 2, 2, 2, 2]), 2))); // Both sides disappear
        Assert.Equal(new int?[] { 2, 2, null, null, 3 }, Tree.Values(test.RemoveLeafNodes(Tree.Make([2, 2, 2, 2, 3]), 2))); // The 3 keeps its parents
    }

    [Fact]
    public void LongChain()
    {
        var test = new Solution();
        // Every 2 becomes a leaf once the one below it is gone
        var valuesList = new List<int?> { 1 };
        for (int i = 1; i < 1000; i++) valuesList.AddRange([null, i == 0 ? 1 : 2]);
        int?[] values = valuesList.ToArray();
        Assert.Equal(new int?[] { 1 }, Tree.Values(test.RemoveLeafNodes(Tree.Make(values), 2)));
    }

    [Fact]
    public void FullTree()
    {
        var test = new Solution();
        int?[] values = Enumerable.Range(0, 1023).Select(i => (int?)(7)).ToArray();
        Assert.Equal(new int?[] { }, Tree.Values(test.RemoveLeafNodes(Tree.Make(values), 7)));
    }
}
