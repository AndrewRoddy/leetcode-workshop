using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal("MMMDCCXLIX", test.IntToRoman(3749));
        Assert.Equal("LVIII", test.IntToRoman(58));
        Assert.Equal("MCMXCIV", test.IntToRoman(1994));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal("I", test.IntToRoman(1));
        Assert.Equal("IV", test.IntToRoman(4));
        Assert.Equal("X", test.IntToRoman(10));
        Assert.Equal("CDXLIV", test.IntToRoman(444));
        Assert.Equal("MMM", test.IntToRoman(3000));
        Assert.Equal("MMMDCCCLXXXVIII", test.IntToRoman(3888)); // The longest one
        Assert.Equal("MMMCMXCIX", test.IntToRoman(3999));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal("IX", test.IntToRoman(9));
        Assert.Equal("XL", test.IntToRoman(40));
        Assert.Equal("XC", test.IntToRoman(90));
        Assert.Equal("CD", test.IntToRoman(400));
        Assert.Equal("CM", test.IntToRoman(900));
        Assert.Equal("D", test.IntToRoman(500));
        Assert.Equal("MMXXV", test.IntToRoman(2025));
        Assert.Equal("MDCLXVI", test.IntToRoman(1666)); // One of each
    }
}
