using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 1, 3, 9 }, test.LargestValues(Tree.Make([1, 3, 2, 5, 3, null, 9])));
        Assert.Equal(new int[] { 1, 3 }, test.LargestValues(Tree.Make([1, 2, 3])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { }, test.LargestValues(Tree.Make([])));
        Assert.Equal(new int[] { -5 }, test.LargestValues(Tree.Make([-5])));
        Assert.Equal(new int[] { 0, -1 }, test.LargestValues(Tree.Make([0, -3, -1]))); // A row of negatives
    }
}
