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
}
