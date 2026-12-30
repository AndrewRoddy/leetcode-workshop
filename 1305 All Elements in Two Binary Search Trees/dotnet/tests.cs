using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 0, 1, 1, 2, 3, 4 }, test.GetAllElements(Tree.Make([2, 1, 4]), Tree.Make([1, 0, 3])));
        Assert.Equal(new int[] { 1, 1, 8, 8 }, test.GetAllElements(Tree.Make([1, null, 8]), Tree.Make([8, 1])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { }, test.GetAllElements(Tree.Make([]), Tree.Make([])));
        Assert.Equal(new int[] { 1, 5, 7 }, test.GetAllElements(Tree.Make([]), Tree.Make([5, 1, 7])));
        Assert.Equal(new int[] { -10, 0, 10 }, test.GetAllElements(Tree.Make([0, -10, 10]), Tree.Make([])));
        Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6 }, test.GetAllElements(Tree.Make([2, 1, 3]), Tree.Make([5, 4, 6])));
    }
}
