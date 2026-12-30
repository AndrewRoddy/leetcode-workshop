using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(22, test.SumRootToLeaf(Tree.Make([1, 0, 1, 0, 1, 0, 1])));
        Assert.Equal(0, test.SumRootToLeaf(Tree.Make([0])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.SumRootToLeaf(Tree.Make([1])));
        Assert.Equal(3, test.SumRootToLeaf(Tree.Make([1, 1]))); // Only one leaf
        Assert.Equal(2, test.SumRootToLeaf(Tree.Make([1, null, 0])));
        Assert.Equal(3, test.SumRootToLeaf(Tree.Make([0, 1, 0, null, 1]))); // Starts with a 0
    }
}
