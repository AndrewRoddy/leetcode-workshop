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
}
