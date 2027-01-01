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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(4, test.DiameterOfBinaryTree(Tree.Make([1, 2, null, 3, 4, 5, null, null, 6]))); // The longest path is under the 2
    }

    [Fact]
    public void LongChain()
    {
        var test = new Solution();
        var valuesList = new List<int?> { 0 };
        for (int i = 1; i < 1000; i++) valuesList.AddRange([null, i % 100]);
        int?[] values = valuesList.ToArray();
        Assert.Equal(999, test.DiameterOfBinaryTree(Tree.Make(values)));
    }

    [Fact]
    public void FullTree()
    {
        var test = new Solution();
        // 10 levels, so the longest path goes down 9 on each side
        int?[] values = Enumerable.Range(0, 1023).Select(i => (int?)(i % 100)).ToArray();
        Assert.Equal(18, test.DiameterOfBinaryTree(Tree.Make(values)));
    }
}
