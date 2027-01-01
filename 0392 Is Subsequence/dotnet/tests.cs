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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.True(test.IsSubsequence("aaa", "aabaa"));
        Assert.False(test.IsSubsequence("aaaaa", "aabaa")); // One a short
        Assert.True(test.IsSubsequence("b", "abc"));
        Assert.True(test.IsSubsequence("abc", "abcd"));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // The longest strings LeetCode allows
        string s = new string('a', 50) + new string('b', 50);
        string t = new string('a', 5000) + new string('b', 5000);
        Assert.True(test.IsSubsequence(s, t));
    }

    [Fact]
    public void BiggestWrongOrder()
    {
        var test = new Solution();
        string s = new string('b', 50) + new string('a', 50);
        string t = new string('a', 5000) + new string('b', 5000);
        Assert.False(test.IsSubsequence(s, t));
    }
}
