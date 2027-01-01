using Xunit;

public class Tests
{
    // The answer can be in any order, so sort before comparing
    private static IEnumerable<T> Sorted<T>(IEnumerable<T> items)
    {
        return items.Order();
    }

    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new string[] { "((()))", "(()())", "(())()", "()(())", "()()()" }), Sorted(test.GenerateParenthesis(3)));
        Assert.Equal(Sorted(new string[] { "()" }), Sorted(test.GenerateParenthesis(1)));
    }

    [Fact]
    public void TwoPairs()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new string[] { "(())", "()()" }), Sorted(test.GenerateParenthesis(2)));
    }

    [Fact]
    public void FourPairs()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new string[] { "(((())))", "((()()))", "((())())", "((()))()", "(()(()))", "(()()())", "(()())()", "(())(())", "(())()()", "()((()))", "()(()())", "()(())()", "()()(())", "()()()()" }), Sorted(test.GenerateParenthesis(4)));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new string[] { "((((()))))", "(((()())))", "(((())()))", "(((()))())", "(((())))()", "((()(())))", "((()()()))", "((()())())", "((()()))()", "((())(()))", "((())()())", "((())())()", "((()))(())", "((()))()()", "(()((())))", "(()(()()))", "(()(())())", "(()(()))()", "(()()(()))", "(()()()())", "(()()())()", "(()())(())", "(()())()()", "(())((()))", "(())(()())", "(())(())()", "(())()(())", "(())()()()", "()(((())))", "()((()()))", "()((())())", "()((()))()", "()(()(()))", "()(()()())", "()(()())()", "()(())(())", "()(())()()", "()()((()))", "()()(()())", "()()(())()", "()()()(())", "()()()()()" }), Sorted(test.GenerateParenthesis(5)));
    }
}
