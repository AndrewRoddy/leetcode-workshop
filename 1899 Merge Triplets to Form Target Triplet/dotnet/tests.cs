using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(test.MergeTriplets([[2, 5, 3], [1, 8, 4], [1, 7, 5]], [2, 7, 5]));
        Assert.False(test.MergeTriplets([[3, 4, 5], [4, 5, 6]], [3, 2, 5]));
        Assert.True(test.MergeTriplets([[2, 5, 3], [2, 3, 4], [1, 2, 5], [5, 2, 3]], [5, 5, 5]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.True(test.MergeTriplets([[1, 2, 3]], [1, 2, 3])); // Already there
        Assert.False(test.MergeTriplets([[1, 2, 3]], [3, 2, 1]));
        Assert.False(test.MergeTriplets([[5, 1, 9], [1, 5, 1], [1, 1, 5]], [5, 5, 5])); // The only 5 in front comes with a 9
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.True(test.MergeTriplets([[1, 1, 1], [5, 1, 1], [1, 5, 1]], [5, 5, 1]));
        Assert.False(test.MergeTriplets([[3, 5, 1], [10, 5, 7]], [3, 5, 7])); // The only 7 comes with a 10
        Assert.False(test.MergeTriplets([[2, 2, 2]], [1, 1, 1]));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 100,000 triplets, the most LeetCode allows
        int[][] triplets = Enumerable.Range(0, 100000).Select(i => new int[] { 1, 1, i % 999 + 1 }).ToArray();
        Assert.True(test.MergeTriplets(triplets, [1, 1, 999]));
    }

    [Fact]
    public void BiggestNoMatch()
    {
        var test = new Solution();
        int[][] triplets = Enumerable.Range(0, 100000).Select(i => new int[] { 1, 1, i % 999 + 1 }).ToArray();
        Assert.False(test.MergeTriplets(triplets, [2, 1, 999]));
    }
}
