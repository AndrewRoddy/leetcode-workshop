using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(2, test.MinOperations("yz"));
        Assert.Equal(0, test.MinOperations("a"));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.MinOperations("aaaaaaaaaa"));
        Assert.Equal(1, test.MinOperations("z"));
        Assert.Equal(25, test.MinOperations("b"));
        Assert.Equal(25, test.MinOperations("zab")); // Smallest letter isn't first
        Assert.Equal(25, test.MinOperations("abcz"));
    }
}
