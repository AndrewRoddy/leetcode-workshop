using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int?[] { 30, 36, 21, 36, 35, 26, 15, null, null, null, 33, null, null, null, 8 }, Tree.Values(test.BstToGst(Tree.Make([4, 1, 6, 0, 2, 5, 7, null, null, null, 3, null, null, null, 8]))));
        Assert.Equal(new int?[] { 1, null, 1 }, Tree.Values(test.BstToGst(Tree.Make([0, null, 1]))));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int?[] { 5 }, Tree.Values(test.BstToGst(Tree.Make([5]))));
        Assert.Equal(new int?[] { 5, 6, 3 }, Tree.Values(test.BstToGst(Tree.Make([2, 1, 3]))));
        Assert.Equal(new int?[] { 3, 5, null, 6 }, Tree.Values(test.BstToGst(Tree.Make([3, 2, null, 1]))));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int?[] { 3, 5, null, 6 }, Tree.Values(test.BstToGst(Tree.Make([3, 2, null, 1])))); // Only left sides
        Assert.Equal(new int?[] { 5, 6, 3, null, 6 }, Tree.Values(test.BstToGst(Tree.Make([2, 0, 3, null, 1]))));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 100 nodes in one long chain, the most LeetCode allows
        var valuesList = new List<int?> { 1 };
        for (int i = 1; i < 100; i++) valuesList.AddRange([null, i + 1]);
        int?[] values = valuesList.ToArray();
        var expectedList = new List<int?> { 5050 };
        for (int i = 1; i < 100; i++) expectedList.AddRange([null, (10100 - i * (i + 1)) / 2]);
        int?[] expected = expectedList.ToArray();
        Assert.Equal(expected, Tree.Values(test.BstToGst(Tree.Make(values))));
    }
}
