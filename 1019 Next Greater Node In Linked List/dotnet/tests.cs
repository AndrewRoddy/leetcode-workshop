using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 5, 5, 0 }, test.NextLargerNodes(Linked.Make([2, 1, 5])));
        Assert.Equal(new int[] { 7, 0, 5, 5, 0 }, test.NextLargerNodes(Linked.Make([2, 7, 4, 3, 5])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 0 }, test.NextLargerNodes(Linked.Make([1])));
        Assert.Equal(new int[] { 0, 0, 0 }, test.NextLargerNodes(Linked.Make([3, 3, 3]))); // Equal is not larger
        Assert.Equal(new int[] { 2, 3, 0 }, test.NextLargerNodes(Linked.Make([1, 2, 3])));
        Assert.Equal(new int[] { 0, 0, 0 }, test.NextLargerNodes(Linked.Make([3, 2, 1])));
    }
}
