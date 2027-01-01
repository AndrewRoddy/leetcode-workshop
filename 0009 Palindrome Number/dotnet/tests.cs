using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(test.IsPalindrome(121));
        Assert.False(test.IsPalindrome(-121));
        Assert.False(test.IsPalindrome(10));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.True(test.IsPalindrome(0));
        Assert.True(test.IsPalindrome(7));
        Assert.True(test.IsPalindrome(1221));
        Assert.False(test.IsPalindrome(1231));
        Assert.False(test.IsPalindrome(int.MaxValue));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.True(test.IsPalindrome(1001)); // Zeros in the middle
        Assert.False(test.IsPalindrome(1000021));
        Assert.False(test.IsPalindrome(1000030001));
        Assert.True(test.IsPalindrome(2147447412)); // The biggest palindrome that fits in 32 bits
        Assert.False(test.IsPalindrome(1234567899)); // Doesn't fit in 32 bits once reversed
    }
}
