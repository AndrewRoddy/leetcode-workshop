using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(3, test.NumberOfArithmeticSlices([1, 2, 3, 4]));
        Assert.Equal(0, test.NumberOfArithmeticSlices([1]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.NumberOfArithmeticSlices([1, 2]));
        Assert.Equal(3, test.NumberOfArithmeticSlices([7, 7, 7, 7])); // A difference of 0
        Assert.Equal(2, test.NumberOfArithmeticSlices([1, 2, 3, 8, 9, 10])); // Two separate sections
        Assert.Equal(6, test.NumberOfArithmeticSlices([9, 6, 3, 0, -3]));
        Assert.Equal(0, test.NumberOfArithmeticSlices([1, 2, 4, 8]));
    }
}
