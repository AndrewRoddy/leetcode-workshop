using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal("ca", test.RemoveDuplicates("abbaca"));
        Assert.Equal("ay", test.RemoveDuplicates("azxxzy"));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal("a", test.RemoveDuplicates("a"));
        Assert.Equal("", test.RemoveDuplicates("aa"));
        Assert.Equal("a", test.RemoveDuplicates("aaa")); // Only two are removed at a time
        Assert.Equal("", test.RemoveDuplicates("abccba"));
        Assert.Equal("abc", test.RemoveDuplicates("abc"));
    }

    [Fact]
    public void Biggest()
    {
        // About 100,000 letters, the most LeetCode allows. Everything between z and y cancels out from the middle
        // Starting over after every removal takes billions of steps
        var test = new Solution();
        string first = string.Concat(Enumerable.Repeat("ab", 24999));
        string second = string.Concat(Enumerable.Repeat("ba", 24999));
        Assert.Equal("zy", test.RemoveDuplicates("z" + first + second + "y"));
    }
}
