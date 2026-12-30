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
}
