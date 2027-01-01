using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int?[] { 30, 36, 21, 36, 35, 26, 15, null, null, null, 33, null, null, null, 8 }, Tree.Values(test.ConvertBST(Tree.Make([4, 1, 6, 0, 2, 5, 7, null, null, null, 3, null, null, null, 8]))));
        Assert.Equal(new int?[] { 1, null, 1 }, Tree.Values(test.ConvertBST(Tree.Make([0, null, 1]))));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int?[] { }, Tree.Values(test.ConvertBST(Tree.Make([]))));
        Assert.Equal(new int?[] { 7, 9, 4, 10 }, Tree.Values(test.ConvertBST(Tree.Make([3, 2, 4, 1]))));
        Assert.Equal(new int?[] { 1, -2, 2 }, Tree.Values(test.ConvertBST(Tree.Make([-1, -3, 2])))); // Negative numbers
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int?[] { 5, 6, 3, null, 6 }, Tree.Values(test.ConvertBST(Tree.Make([2, 0, 3, null, 1]))));
    }

    [Fact]
    public void LongChain()
    {
        var test = new Solution();
        var valuesList = new List<int?> { 1 };
        for (int i = 1; i < 1000; i++) valuesList.AddRange([null, i + 1]);
        int?[] values = valuesList.ToArray();
        var expectedList = new List<int?> { 500500 };
        for (int i = 1; i < 1000; i++) expectedList.AddRange([null, (1001000 - i * (i + 1)) / 2]);
        int?[] expected = expectedList.ToArray();
        Assert.Equal(expected, Tree.Values(test.ConvertBST(Tree.Make(values))));
    }
}
