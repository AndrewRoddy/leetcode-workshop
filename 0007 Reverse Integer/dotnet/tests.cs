using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(321, test.Reverse(123));
        Assert.Equal(-321, test.Reverse(-123));
        Assert.Equal(21, test.Reverse(120));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.Reverse(0));
        Assert.Equal(-2143847412, test.Reverse(-2147483412));
    }

    [Fact]
    public void TooBig()
    {
        // Doesn't fit in 32 bits once reversed
        var test = new Solution();
        Assert.Equal(0, test.Reverse(1534236469));
        Assert.Equal(0, test.Reverse(int.MaxValue));
        Assert.Equal(0, test.Reverse(int.MinValue));
    }
}
