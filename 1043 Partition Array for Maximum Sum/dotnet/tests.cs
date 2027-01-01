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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(30, test.MaxSumAfterPartitioning([10, 9, 3, 2], 2)); // Two groups of two
        Assert.Equal(36, test.MaxSumAfterPartitioning([9, 1, 1, 9], 3)); // The big ones go at the ends of different groups
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 500 numbers, the most LeetCode allows. Too slow without saving earlier answers
        int[] arr = Enumerable.Range(0, 500).Select(i => 1000).ToArray();
        Assert.Equal(500000, test.MaxSumAfterPartitioning(arr, 10));
    }

    [Fact]
    public void OneSection()
    {
        var test = new Solution();
        // Everything becomes the last number
        int[] arr = Enumerable.Range(0, 500).Select(i => i + 1).ToArray();
        Assert.Equal(250000, test.MaxSumAfterPartitioning(arr, 500));
    }
}
