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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int?[] { 1 }, Tree.Values(test.PruneTree(Tree.Make([1, 0, 0, 0, 0, 0, 0]))));
        Assert.Equal(new int?[] { 0, 0, null, null, 1 }, Tree.Values(test.PruneTree(Tree.Make([0, 0, 0, 0, 1])))); // The 1 keeps its parents
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 200 nodes in one long chain, the most LeetCode allows
        var valuesList = new List<int?> { 1 };
        for (int i = 1; i < 200; i++) valuesList.AddRange([null, i == 0 ? 1 : 0]);
        int?[] values = valuesList.ToArray();
        Assert.Equal(new int?[] { 1 }, Tree.Values(test.PruneTree(Tree.Make(values))));
    }

    [Fact]
    public void BiggestKept()
    {
        var test = new Solution();
        // The 1 at the end keeps everything
        var valuesList = new List<int?> { 0 };
        for (int i = 1; i < 200; i++) valuesList.AddRange([null, i == 199 ? 1 : 0]);
        int?[] values = valuesList.ToArray();
        var expectedList = new List<int?> { 0 };
        for (int i = 1; i < 200; i++) expectedList.AddRange([null, i == 199 ? 1 : 0]);
        int?[] expected = expectedList.ToArray();
        Assert.Equal(expected, Tree.Values(test.PruneTree(Tree.Make(values))));
    }
}
