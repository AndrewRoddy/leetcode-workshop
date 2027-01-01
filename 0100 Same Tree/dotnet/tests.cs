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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.False(test.IsSameTree(Tree.Make([1, 2, null, 3]), Tree.Make([1, 2, null, null, 3]))); // Same values, but the 3 is on the other side
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 100 nodes in one long chain, the most LeetCode allows
        var values1List = new List<int?> { 0 };
        for (int i = 1; i < 100; i++) values1List.AddRange([null, i]);
        int?[] values1 = values1List.ToArray();
        var values2List = new List<int?> { 0 };
        for (int i = 1; i < 100; i++) values2List.AddRange([null, i]);
        int?[] values2 = values2List.ToArray();
        Assert.True(test.IsSameTree(Tree.Make(values1), Tree.Make(values2)));
    }

    [Fact]
    public void Mirrored()
    {
        var test = new Solution();
        // The same values, but on opposite sides
        var values1List = new List<int?> { 0 };
        for (int i = 1; i < 100; i++) values1List.AddRange([i, null]);
        int?[] values1 = values1List.ToArray();
        var values2List = new List<int?> { 0 };
        for (int i = 1; i < 100; i++) values2List.AddRange([null, i]);
        int?[] values2 = values2List.ToArray();
        Assert.False(test.IsSameTree(Tree.Make(values1), Tree.Make(values2)));
    }
}
