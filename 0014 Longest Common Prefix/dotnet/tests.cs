using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal("fl", test.LongestCommonPrefix(["flower", "flow", "flight"]));
        Assert.Equal("", test.LongestCommonPrefix(["dog", "racecar", "car"]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal("alone", test.LongestCommonPrefix(["alone"]));
        Assert.Equal("", test.LongestCommonPrefix(["", "b"]));
        Assert.Equal("a", test.LongestCommonPrefix(["ab", "a"])); // The whole second string
        Assert.Equal("same", test.LongestCommonPrefix(["same", "same", "same"]));
        Assert.Equal("c", test.LongestCommonPrefix(["cir", "car"]));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal("", test.LongestCommonPrefix(["xab", "yab"])); // They share an end, not a start
        Assert.Equal("ab", test.LongestCommonPrefix(["abcd", "ab", "abce"]));
        Assert.Equal("ab", test.LongestCommonPrefix(["abab", "aba", "abc"]));
        Assert.Equal("flowe", test.LongestCommonPrefix(["flower", "flower", "flowed"]));
        Assert.Equal("", test.LongestCommonPrefix(["a", ""]));
    }
}
