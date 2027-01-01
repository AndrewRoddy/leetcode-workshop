using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal("1(2(4))(3)", test.Tree2str(Tree.Make([1, 2, 3, 4])));
        Assert.Equal("1(2()(4))(3)", test.Tree2str(Tree.Make([1, 2, 3, null, 4])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal("5", test.Tree2str(Tree.Make([5])));
        Assert.Equal("-1()(-2)", test.Tree2str(Tree.Make([-1, null, -2])));
        Assert.Equal("1(2)", test.Tree2str(Tree.Make([1, 2])));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal("0()(0)", test.Tree2str(Tree.Make([0, null, 0]))); // A 0 still counts as a node
        Assert.Equal("1(2(4)(5))(3(6)(7))", test.Tree2str(Tree.Make([1, 2, 3, 4, 5, 6, 7])));
    }

    [Fact]
    public void LongChain()
    {
        var test = new Solution();
        var valuesList = new List<int?> { 0 };
        for (int i = 1; i < 1000; i++) valuesList.AddRange([0, null]);
        int?[] values = valuesList.ToArray();
        string expected = string.Concat(Enumerable.Repeat("0(", 999)) + "0" + new string(')', 999);
        Assert.Equal(expected, test.Tree2str(Tree.Make(values)));
    }
}
