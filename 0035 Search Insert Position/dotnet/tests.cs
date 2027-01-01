using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(2, test.SearchInsert([1, 3, 5, 6], 5));
        Assert.Equal(1, test.SearchInsert([1, 3, 5, 6], 2));
        Assert.Equal(4, test.SearchInsert([1, 3, 5, 6], 7));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.SearchInsert([1, 3, 5, 6], 0)); // At the start
        Assert.Equal(0, test.SearchInsert([1], 1));
        Assert.Equal(1, test.SearchInsert([1], 2));
        Assert.Equal(3, test.SearchInsert([-5, -2, 0, 4, 9], 4));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(1, test.SearchInsert([1, 3], 2));
        Assert.Equal(0, test.SearchInsert([1, 3, 5], 1));
        Assert.Equal(2, test.SearchInsert([1, 3, 5], 5));
        Assert.Equal(1, test.SearchInsert([-10000, 10000], 0));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 10,000 numbers, the most LeetCode allows
        int[] nums = Enumerable.Range(0, 10000).Select(i => i * 2 - 10000).ToArray();
        Assert.Equal(9999, test.SearchInsert(nums, 9998));
    }

    [Fact]
    public void BiggestMissing()
    {
        var test = new Solution();
        // 1 isn't there, but it would go right after the 0
        int[] nums = Enumerable.Range(0, 10000).Select(i => i * 2 - 10000).ToArray();
        Assert.Equal(5001, test.SearchInsert(nums, 1));
    }
}
