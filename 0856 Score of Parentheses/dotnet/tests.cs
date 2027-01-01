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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(3, test.ScoreOfParentheses("(())()"));
        Assert.Equal(8, test.ScoreOfParentheses("((()()))"));
        Assert.Equal(7, test.ScoreOfParentheses("()(())(()())"));
    }

    [Fact]
    public void Deepest()
    {
        var test = new Solution();
        // 50 brackets, the most LeetCode allows. Doubles 24 times
        string s = new string('(', 25) + new string(')', 25);
        Assert.Equal(16777216, test.ScoreOfParentheses(s));
    }

    [Fact]
    public void Widest()
    {
        var test = new Solution();
        string s = string.Concat(Enumerable.Repeat("()", 25));
        Assert.Equal(25, test.ScoreOfParentheses(s));
    }
}
