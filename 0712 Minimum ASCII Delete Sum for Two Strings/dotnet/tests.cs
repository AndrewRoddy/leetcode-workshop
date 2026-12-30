using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(231, test.MinimumDeleteSum("sea", "eat"));
        Assert.Equal(403, test.MinimumDeleteSum("delete", "leet"));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.MinimumDeleteSum("abc", "abc"));
        Assert.Equal(195, test.MinimumDeleteSum("a", "b")); // Nothing in common
        Assert.Equal(194, test.MinimumDeleteSum("ab", "ba")); // Keep the b, it costs more
    }
}
