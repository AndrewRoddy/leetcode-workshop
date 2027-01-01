using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 1, 3, 4 }, test.RightSideView(Tree.Make([1, 2, 3, null, 5, null, 4])));
        Assert.Equal(new int[] { 1, 3, 4, 5 }, test.RightSideView(Tree.Make([1, 2, 3, 4, null, null, null, 5])));
        Assert.Equal(new int[] { 1, 3 }, test.RightSideView(Tree.Make([1, null, 3])));
        Assert.Equal(new int[] { }, test.RightSideView(Tree.Make([])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 1, 2 }, test.RightSideView(Tree.Make([1, 2])));
        Assert.Equal(new int[] { 1, 3, 5 }, test.RightSideView(Tree.Make([1, 2, 3, 4, 5])));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 1, 3, 5, 6 }, test.RightSideView(Tree.Make([1, 2, 3, null, 5, null, null, 6]))); // The left side goes deeper
        Assert.Equal(new int[] { 1, 2, 3 }, test.RightSideView(Tree.Make([1, 2, null, null, 3])));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 100 nodes going down the left side, the most LeetCode allows
        var valuesList = new List<int?> { 0 };
        for (int i = 1; i < 100; i++) valuesList.AddRange([i, null]);
        int?[] values = valuesList.ToArray();
        int[] expected = Enumerable.Range(0, 100).ToArray();
        Assert.Equal(expected, test.RightSideView(Tree.Make(values)));
    }
}
