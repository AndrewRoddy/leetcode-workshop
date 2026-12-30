using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(2, test.MinSetSize([3, 3, 3, 3, 5, 5, 5, 2, 2, 7]));
        Assert.Equal(1, test.MinSetSize([7, 7, 7, 7, 7, 7]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.MinSetSize([1, 9]));
        Assert.Equal(3, test.MinSetSize([1, 2, 3, 4, 5, 6])); // All different
        Assert.Equal(1, test.MinSetSize([1, 1, 2, 3])); // Exactly half
    }
}
