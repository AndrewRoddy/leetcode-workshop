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
}
