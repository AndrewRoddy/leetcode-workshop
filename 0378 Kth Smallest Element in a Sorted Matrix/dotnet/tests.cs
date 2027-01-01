using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(13, test.KthSmallest([[1, 5, 9], [10, 11, 13], [12, 13, 15]], 8));
        Assert.Equal(-5, test.KthSmallest([[-5]], 1));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.KthSmallest([[1, 2], [1, 3]], 2)); // A repeat
        Assert.Equal(3, test.KthSmallest([[1, 2], [1, 3]], 4)); // The largest
        Assert.Equal(1, test.KthSmallest([[-9, -4, 0], [-7, 2, 5], [1, 3, 8]], 5));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(11, test.KthSmallest([[1, 3, 5], [6, 7, 12], [11, 14, 14]], 6));
        Assert.Equal(5, test.KthSmallest([[1, 2, 3], [4, 5, 6], [7, 8, 9]], 5));
        Assert.Equal(1000000000, test.KthSmallest([[-1000000000, 0], [0, 1000000000]], 4));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 300 by 300, the most LeetCode allows. The 299 is on the diagonal, right in the middle
        int[][] matrix = Enumerable.Range(0, 300).Select(row => Enumerable.Range(0, 300).Select(column => row + column).ToArray()).ToArray();
        Assert.Equal(299, test.KthSmallest(matrix, 45000));
    }

    [Fact]
    public void BiggestLast()
    {
        var test = new Solution();
        int[][] matrix = Enumerable.Range(0, 300).Select(row => Enumerable.Range(0, 300).Select(column => row + column).ToArray()).ToArray();
        Assert.Equal(598, test.KthSmallest(matrix, 90000));
    }
}
