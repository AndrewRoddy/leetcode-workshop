using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 1, 2, 3 }, test.PreorderTraversal(Tree.Make([1, null, 2, 3])));
        Assert.Equal(new int[] { }, test.PreorderTraversal(Tree.Make([])));
        Assert.Equal(new int[] { 1 }, test.PreorderTraversal(Tree.Make([1])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 4, 2, 1, 3, 6, 5, 7 }, test.PreorderTraversal(Tree.Make([4, 2, 6, 1, 3, 5, 7])));
        Assert.Equal(new int[] { 3, 2, 1 }, test.PreorderTraversal(Tree.Make([3, 2, null, 1])));
        Assert.Equal(new int[] { -1, -2 }, test.PreorderTraversal(Tree.Make([-1, null, -2])));
    }
}
