using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(8, test.CountNegatives([[4, 3, 2, -1], [3, 2, 1, -1], [1, 1, -1, -2], [-1, -1, -2, -3]]));
        Assert.Equal(0, test.CountNegatives([[3, 2], [1, 0]]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.CountNegatives([[-1]]));
        Assert.Equal(0, test.CountNegatives([[0]]));
        Assert.Equal(1, test.CountNegatives([[5, 1, 0, -5]])); // One row
        Assert.Equal(2, test.CountNegatives([[2], [-1], [-1]])); // One column
        Assert.Equal(4, test.CountNegatives([[-1, -2], [-3, -4]]));
    }
}
