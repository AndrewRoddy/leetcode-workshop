using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(4, test.MaxIceCream([1, 3, 2, 4, 1], 7));
        Assert.Equal(0, test.MaxIceCream([10, 6, 8, 7, 7, 8], 5));
        Assert.Equal(6, test.MaxIceCream([1, 6, 3, 1, 2, 5], 20));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.MaxIceCream([5], 5));
        Assert.Equal(1, test.MaxIceCream([5, 1], 5));
        Assert.Equal(2, test.MaxIceCream([100000, 100000, 100000], 250000));
    }
}
