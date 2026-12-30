using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal("0/1", test.FractionAddition("-1/2+1/2"));
        Assert.Equal("1/3", test.FractionAddition("-1/2+1/2+1/3"));
        Assert.Equal("-1/6", test.FractionAddition("1/3-1/2"));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal("2/1", test.FractionAddition("5/3+1/3")); // A whole number
        Assert.Equal("7/10", test.FractionAddition("7/10"));
        Assert.Equal("-1/1", test.FractionAddition("-1/10-9/10")); // Two digits
        Assert.Equal("13/12", test.FractionAddition("1/2+1/3+1/4"));
    }
}
