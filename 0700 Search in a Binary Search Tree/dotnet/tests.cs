using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int?[] { 2, 1, 3 }, Tree.Values(test.SearchBST(Tree.Make([4, 2, 7, 1, 3]), 2)));
        Assert.Equal(new int?[] { }, Tree.Values(test.SearchBST(Tree.Make([4, 2, 7, 1, 3]), 5)));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int?[] { 1 }, Tree.Values(test.SearchBST(Tree.Make([1]), 1)));
        Assert.Equal(new int?[] { }, Tree.Values(test.SearchBST(Tree.Make([1]), 2)));
        Assert.Equal(new int?[] { 4, 2, 7, 1, 3 }, Tree.Values(test.SearchBST(Tree.Make([4, 2, 7, 1, 3]), 4))); // The root itself
        Assert.Equal(new int?[] { 12 }, Tree.Values(test.SearchBST(Tree.Make([10, 5, 15, null, 8, 12]), 12)));
    }
}
