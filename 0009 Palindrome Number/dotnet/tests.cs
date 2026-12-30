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
}
