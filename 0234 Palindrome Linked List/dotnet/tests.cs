using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(test.IsPalindrome(Linked.Make([1, 2, 2, 1])));
        Assert.False(test.IsPalindrome(Linked.Make([1, 2])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.True(test.IsPalindrome(Linked.Make([1])));
        Assert.True(test.IsPalindrome(Linked.Make([1, 2, 1])));
        Assert.False(test.IsPalindrome(Linked.Make([1, 2, 3, 1])));
        Assert.False(test.IsPalindrome(Linked.Make([1, 1, 2, 1])));
    }
}
