using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(test.IsValid("()"));
        Assert.True(test.IsValid("()[]{}"));
        Assert.False(test.IsValid("(]"));
        Assert.True(test.IsValid("([])"));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.False(test.IsValid("(")); // Never closed
        Assert.False(test.IsValid(")"));
        Assert.False(test.IsValid("([)]")); // Closed in the wrong order
        Assert.False(test.IsValid("(("));
        Assert.True(test.IsValid("{[()()]}"));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.False(test.IsValid("){"));
        Assert.False(test.IsValid("}{")); // One of each, in the wrong order
        Assert.False(test.IsValid("()]")); // An extra one at the end
        Assert.True(test.IsValid("[({})]"));
        Assert.False(test.IsValid("(()"));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 10,000 brackets, the most LeetCode allows
        string s = new string('(', 5000) + new string(')', 5000);
        Assert.True(test.IsValid(s));
    }

    [Fact]
    public void BiggestWrongEnd()
    {
        var test = new Solution();
        // Only the last bracket is wrong
        string s = new string('(', 5000) + new string(')', 4999) + "]";
        Assert.False(test.IsValid(s));
    }
}
