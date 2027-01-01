using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(8, test.NumTilePossibilities("AAB"));
        Assert.Equal(188, test.NumTilePossibilities("AAABBC"));
        Assert.Equal(1, test.NumTilePossibilities("V"));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(2, test.NumTilePossibilities("AA"));
        Assert.Equal(4, test.NumTilePossibilities("AB"));
        Assert.Equal(7, test.NumTilePossibilities("AAAAAAA"));
        Assert.Equal(13699, test.NumTilePossibilities("ABCDEFG")); // All different
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(18, test.NumTilePossibilities("AABB"));
        Assert.Equal(15, test.NumTilePossibilities("ABC"));
        Assert.Equal(447, test.NumTilePossibilities("AAABBBC"));
    }
}
