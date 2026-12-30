using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(13, test.GetKth(12, 15, 2));
        Assert.Equal(7, test.GetKth(7, 11, 4));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.GetKth(1, 1, 1));
        Assert.Equal(13, test.GetKth(10, 20, 5));
        Assert.Equal(570, test.GetKth(1, 1000, 777));
    }
}
