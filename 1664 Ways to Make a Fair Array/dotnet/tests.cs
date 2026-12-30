using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(1, test.WaysToMakeFair([2, 1, 6, 4]));
        Assert.Equal(3, test.WaysToMakeFair([1, 1, 1]));
        Assert.Equal(0, test.WaysToMakeFair([1, 2, 3]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.WaysToMakeFair([5])); // An empty array is fair
        Assert.Equal(0, test.WaysToMakeFair([3, 4]));
        Assert.Equal(2, test.WaysToMakeFair([4, 1, 1, 2, 5, 1, 5, 4]));
    }
}
