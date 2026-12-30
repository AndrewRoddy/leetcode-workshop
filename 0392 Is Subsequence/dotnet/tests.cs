using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(test.IsSubsequence("abc", "ahbgdc"));
        Assert.False(test.IsSubsequence("axc", "ahbgdc"));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.True(test.IsSubsequence("", "abc"));
        Assert.False(test.IsSubsequence("a", ""));
        Assert.True(test.IsSubsequence("", ""));
        Assert.False(test.IsSubsequence("acb", "ahbgdc")); // Right letters, wrong order
        Assert.False(test.IsSubsequence("aa", "a"));
    }
}
