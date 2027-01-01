using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Contains(test.MinRemoveToMakeValid("lee(t(c)o)de)"), new string[] { "lee(t(c)o)de", "lee(t(c)ode)", "lee(t(co)de)" });
        Assert.Contains(test.MinRemoveToMakeValid("a)b(c)d"), new string[] { "ab(c)d" });
        Assert.Contains(test.MinRemoveToMakeValid("))(("), new string[] { "" });
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Contains(test.MinRemoveToMakeValid("abc"), new string[] { "abc" });
        Assert.Contains(test.MinRemoveToMakeValid("(a(b(c)d)"), new string[] { "(a(bc)d)", "(ab(c)d)", "a(b(c)d)" });
        Assert.Contains(test.MinRemoveToMakeValid(")a("), new string[] { "a" });
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Contains(test.MinRemoveToMakeValid("())()((("), new string[] { "()()" });
        Assert.Contains(test.MinRemoveToMakeValid("("), new string[] { "" });
        Assert.Contains(test.MinRemoveToMakeValid("a(b)c"), new string[] { "a(b)c" }); // Nothing to remove
        Assert.Contains(test.MinRemoveToMakeValid("((a)"), new string[] { "(a)" });
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 100,000 brackets, the most LeetCode allows. None of them match
        string s = new string(')', 50000) + new string('(', 50000);
        Assert.Contains(test.MinRemoveToMakeValid(s), new string[] { "" });
    }

    [Fact]
    public void BiggestMixed()
    {
        var test = new Solution();
        // Only the letter in the middle is left
        string s = new string(')', 50000) + "x" + new string('(', 49999);
        Assert.Contains(test.MinRemoveToMakeValid(s), new string[] { "x" });
    }
}
