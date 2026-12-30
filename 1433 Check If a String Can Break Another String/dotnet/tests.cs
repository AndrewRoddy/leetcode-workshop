using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(test.CheckIfCanBreak("abc", "xya"));
        Assert.False(test.CheckIfCanBreak("abe", "acd"));
        Assert.True(test.CheckIfCanBreak("leetcodee", "interview"));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.True(test.CheckIfCanBreak("a", "a"));
        Assert.True(test.CheckIfCanBreak("z", "a")); // s1 breaks s2
        Assert.False(test.CheckIfCanBreak("az", "bb"));
    }
}
