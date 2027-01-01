using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(test.CheckPowersOfThree(12));
        Assert.True(test.CheckPowersOfThree(91));
        Assert.False(test.CheckPowersOfThree(21));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.True(test.CheckPowersOfThree(1));
        Assert.False(test.CheckPowersOfThree(2)); // Would need 1 twice
        Assert.False(test.CheckPowersOfThree(6));
        Assert.True(test.CheckPowersOfThree(4782969)); // 3^14
        Assert.False(test.CheckPowersOfThree(10000000));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.True(test.CheckPowersOfThree(3));
        Assert.True(test.CheckPowersOfThree(4)); // 1 + 3
        Assert.False(test.CheckPowersOfThree(5));
        Assert.True(test.CheckPowersOfThree(4782970)); // 3^14 + 1
        Assert.False(test.CheckPowersOfThree(4782971)); // 3^14 + 1 + 1
        Assert.True(test.CheckPowersOfThree(7174453)); // Every power from 1 to 3^14
        Assert.False(test.CheckPowersOfThree(9565938)); // 3^14 twice
    }
}
