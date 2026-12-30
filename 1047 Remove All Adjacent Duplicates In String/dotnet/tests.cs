using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal("ca", test.RemoveDuplicates("abbaca"));
        Assert.Equal("ay", test.RemoveDuplicates("azxxzy"));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal("a", test.RemoveDuplicates("a"));
        Assert.Equal("", test.RemoveDuplicates("aa"));
        Assert.Equal("a", test.RemoveDuplicates("aaa")); // Only two are removed at a time
        Assert.Equal("", test.RemoveDuplicates("abccba"));
        Assert.Equal("abc", test.RemoveDuplicates("abc"));
    }
}
