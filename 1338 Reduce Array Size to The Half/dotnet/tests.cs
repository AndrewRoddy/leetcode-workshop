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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(3, test.MinSetSize([1, 1, 2, 2, 3, 3, 4, 4, 5, 6]));
        Assert.Equal(5, test.MinSetSize([9, 77, 63, 22, 92, 9, 14, 54, 8, 38, 18, 19, 38, 68, 58, 19]));
        Assert.Equal(1, test.MinSetSize([1, 2, 2, 2])); // The most common isn't first
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 100,000 numbers, the most LeetCode allows. All different
        int[] arr = Enumerable.Range(0, 100000).Select(i => i + 1).ToArray();
        Assert.Equal(50000, test.MinSetSize(arr));
    }

    [Fact]
    public void BiggestPairs()
    {
        var test = new Solution();
        int[] arr = Enumerable.Range(0, 100000).Select(i => i / 2 + 1).ToArray();
        Assert.Equal(25000, test.MinSetSize(arr));
    }
}
