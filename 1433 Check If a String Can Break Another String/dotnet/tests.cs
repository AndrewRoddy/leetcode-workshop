using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(test.CheckIfCanBreak("abc", "xya"));
        Assert.False(test.CheckIfCanBreak("abe", "acd"));
        Assert.True(test.CheckIfCanBreak("leetcodee", "interview"));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.True(test.CheckIfCanBreak("a", "a"));
        Assert.True(test.CheckIfCanBreak("z", "a")); // s1 breaks s2
        Assert.False(test.CheckIfCanBreak("az", "bb"));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.True(test.CheckIfCanBreak("yopumzgd", "pamntyya"));
        Assert.False(test.CheckIfCanBreak("qvzodmpcmcwi", "jyzhkdsmmlai"));
        Assert.True(test.CheckIfCanBreak("aab", "bba")); // s2 breaks s1
        Assert.False(test.CheckIfCanBreak("abz", "bcc"));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 100,000 letters, the most LeetCode allows
        string s1 = string.Concat(Enumerable.Repeat("ba", 50000));
        string s2 = string.Concat(Enumerable.Repeat("cb", 50000));
        Assert.True(test.CheckIfCanBreak(s1, s2));
    }

    [Fact]
    public void BiggestNeither()
    {
        var test = new Solution();
        string s1 = string.Concat(Enumerable.Repeat("az", 50000));
        string s2 = new string('b', 100000);
        Assert.False(test.CheckIfCanBreak(s1, s2));
    }
}
