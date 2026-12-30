using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(5, test.CountVowelStrings(1));
        Assert.Equal(15, test.CountVowelStrings(2));
        Assert.Equal(66045, test.CountVowelStrings(33));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(35, test.CountVowelStrings(3));
        Assert.Equal(316251, test.CountVowelStrings(50)); // The largest n
    }
}
