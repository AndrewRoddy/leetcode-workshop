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
}
