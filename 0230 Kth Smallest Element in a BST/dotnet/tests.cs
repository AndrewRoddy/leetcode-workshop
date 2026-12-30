using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(1, test.KthSmallest(Tree.Make([3, 1, 4, null, 2]), 1));
        Assert.Equal(3, test.KthSmallest(Tree.Make([5, 3, 6, 2, 4, null, null, 1]), 3));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(7, test.KthSmallest(Tree.Make([7]), 1));
        Assert.Equal(6, test.KthSmallest(Tree.Make([5, 3, 6, 2, 4, null, null, 1]), 6)); // The largest
        Assert.Equal(2, test.KthSmallest(Tree.Make([1, null, 2, null, 3]), 2));
    }
}
