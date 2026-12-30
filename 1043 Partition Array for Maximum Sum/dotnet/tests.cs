using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(84, test.MaxSumAfterPartitioning([1, 15, 7, 9, 2, 5, 10], 3));
        Assert.Equal(83, test.MaxSumAfterPartitioning([1, 4, 1, 5, 7, 3, 6, 1, 9, 9, 3], 4));
        Assert.Equal(1, test.MaxSumAfterPartitioning([1], 1));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(6, test.MaxSumAfterPartitioning([3, 1, 2], 1)); // Nothing can change
        Assert.Equal(27, test.MaxSumAfterPartitioning([1, 2, 9], 3)); // One section
        Assert.Equal(0, test.MaxSumAfterPartitioning([0, 0], 2));
    }
}
