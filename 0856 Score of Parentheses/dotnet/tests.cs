using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(1, test.ScoreOfParentheses("()"));
        Assert.Equal(2, test.ScoreOfParentheses("(())"));
        Assert.Equal(2, test.ScoreOfParentheses("()()"));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(6, test.ScoreOfParentheses("(()(()))")); // 2 * (1 + 2 * 1)
        Assert.Equal(5, test.ScoreOfParentheses("((()))()"));
        Assert.Equal(4, test.ScoreOfParentheses("(()())"));
    }
}
