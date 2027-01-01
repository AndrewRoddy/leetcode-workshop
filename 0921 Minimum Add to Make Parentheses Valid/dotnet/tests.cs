using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(1, test.MinAddToMakeValid("())"));
        Assert.Equal(3, test.MinAddToMakeValid("((("));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.MinAddToMakeValid("()"));
        Assert.Equal(2, test.MinAddToMakeValid(")(")); // Even, but in the wrong order
        Assert.Equal(4, test.MinAddToMakeValid("()))(("));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(1, test.MinAddToMakeValid("(()"));
        Assert.Equal(2, test.MinAddToMakeValid("())("));
        Assert.Equal(4, test.MinAddToMakeValid("))(("));
        Assert.Equal(0, test.MinAddToMakeValid("(())()"));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 1000 brackets, the most LeetCode allows
        string s = new string(')', 500) + new string('(', 500);
        Assert.Equal(1000, test.MinAddToMakeValid(s));
    }

    [Fact]
    public void BiggestValid()
    {
        var test = new Solution();
        string s = new string('(', 500) + new string(')', 500);
        Assert.Equal(0, test.MinAddToMakeValid(s));
    }
}
