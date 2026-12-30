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
}
