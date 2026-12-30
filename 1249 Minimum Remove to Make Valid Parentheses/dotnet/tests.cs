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
}
