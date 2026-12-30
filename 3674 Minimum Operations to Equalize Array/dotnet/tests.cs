using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(1, test.MinOperations([1, 2]));
        Assert.Equal(0, test.MinOperations([5, 5, 5]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.MinOperations([7]));
        Assert.Equal(1, test.MinOperations([1, 2, 1])); // First and last match, middle doesn't
        Assert.Equal(1, test.MinOperations([4, 4, 4, 5]));
    }
}
