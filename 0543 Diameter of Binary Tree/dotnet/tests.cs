using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(3, test.DiameterOfBinaryTree(Tree.Make([1, 2, 3, 4, 5])));
        Assert.Equal(1, test.DiameterOfBinaryTree(Tree.Make([1, 2])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.DiameterOfBinaryTree(Tree.Make([1])));
        Assert.Equal(2, test.DiameterOfBinaryTree(Tree.Make([1, null, 2, null, 3])));
        Assert.Equal(6, test.DiameterOfBinaryTree(Tree.Make([1, 2, null, 3, 4, 5, null, null, 6, 7, null, null, 8]))); // The longest path misses the root
    }
}
