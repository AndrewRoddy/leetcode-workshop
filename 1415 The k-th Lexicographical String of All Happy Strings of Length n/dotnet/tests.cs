using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal("c", test.GetHappyString(1, 3));
        Assert.Equal("", test.GetHappyString(1, 4));
        Assert.Equal("cab", test.GetHappyString(3, 9));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal("a", test.GetHappyString(1, 1));
        Assert.Equal("", test.GetHappyString(2, 7)); // Just past the last one
        Assert.Equal("cb", test.GetHappyString(2, 6)); // The last one
        Assert.Equal("abacbabacb", test.GetHappyString(10, 100));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal("aba", test.GetHappyString(3, 1));
        Assert.Equal("cbc", test.GetHappyString(3, 12)); // The last one
        Assert.Equal("", test.GetHappyString(3, 13)); // Just past the last one
        Assert.Equal("bab", test.GetHappyString(3, 5)); // The first one that starts with b
        Assert.Equal("ababababab", test.GetHappyString(10, 1));
    }
}
