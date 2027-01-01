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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(1, test.MinOperations("az"));
        Assert.Equal(14, test.MinOperations("mz"));
        Assert.Equal(25, test.MinOperations("zzzzb")); // Smallest letter at the end
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 500,000 letters, the most LeetCode allows. Only the last one isn't an a
        string s = new string('a', 499999) + "b";
        Assert.Equal(25, test.MinOperations(s));
    }
}
