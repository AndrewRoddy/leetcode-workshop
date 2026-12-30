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
}
