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
}
