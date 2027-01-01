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

    [Fact]
    public void Big()
    {
        var test = new Solution();

        // 31 ones in a row is the biggest number that fits in 32 bits
        var ones = new List<int?> { 1 };
        for (int i = 0; i < 30; i++) ones.AddRange([null, 1]);
        Assert.Equal(2147483647, test.SumRootToLeaf(Tree.Make(ones.ToArray())));

        // A full tree of 511 nodes, with 0 on the left and 1 on the right. The leaves are 256 to 511 in binary
        var full = Enumerable.Range(1, 511).Select(i => (int?)(i % 2)).ToArray();
        Assert.Equal(98176, test.SumRootToLeaf(Tree.Make(full)));
    }
}
