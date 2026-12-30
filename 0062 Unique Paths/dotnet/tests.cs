using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(28, test.UniquePaths(3, 7));
        Assert.Equal(3, test.UniquePaths(3, 2));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.UniquePaths(1, 1));
        Assert.Equal(1, test.UniquePaths(1, 100)); // One row
        Assert.Equal(48620, test.UniquePaths(10, 10));
        Assert.Equal(155117520, test.UniquePaths(16, 16)); // Too slow without saving earlier answers
    }
}
