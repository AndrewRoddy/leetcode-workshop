using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(231, test.MinimumDeleteSum("sea", "eat"));
        Assert.Equal(403, test.MinimumDeleteSum("delete", "leet"));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.MinimumDeleteSum("abc", "abc"));
        Assert.Equal(195, test.MinimumDeleteSum("a", "b")); // Nothing in common
        Assert.Equal(194, test.MinimumDeleteSum("ab", "ba")); // Keep the b, it costs more
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(97, test.MinimumDeleteSum("a", "aa"));
        Assert.Equal(588, test.MinimumDeleteSum("abcd", "dcba")); // Keep the d, it costs the most
        Assert.Equal(1399, test.MinimumDeleteSum("ccaccjp", "fwosarcwge"));
    }

    [Fact]
    public void Big()
    {
        var test = new Solution();
        // 500 letters each, with nothing in common. Too slow without saving earlier answers
        // LeetCode allows 1000, but that can crash recursive Python solutions on Windows
        string s1 = new string('a', 500);
        string s2 = new string('b', 500);
        Assert.Equal(97500, test.MinimumDeleteSum(s1, s2));
    }

    [Fact]
    public void BigShared()
    {
        var test = new Solution();
        // Every a is shared, and nothing else is
        string s1 = string.Concat(Enumerable.Repeat("ab", 250));
        string s2 = string.Concat(Enumerable.Repeat("ac", 250));
        Assert.Equal(49250, test.MinimumDeleteSum(s1, s2));
    }
}
