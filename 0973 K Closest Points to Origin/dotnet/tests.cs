using Xunit;

public class Tests
{
    // The answer can be in any order, so sort before comparing
    private static IEnumerable<string> Sorted<T>(IEnumerable<IEnumerable<T>> items)
    {
        return items.Select(item => string.Join(",", item)).Order(StringComparer.Ordinal);
    }

    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[][] { [-2, 2] }), Sorted(test.KClosest([[1, 3], [-2, 2]], 1)));
        Assert.Equal(Sorted(new int[][] { [3, 3], [-2, 4] }), Sorted(test.KClosest([[3, 3], [5, -1], [-2, 4]], 2)));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[][] { [0, 0] }), Sorted(test.KClosest([[0, 0]], 1)));
        Assert.Equal(Sorted(new int[][] { [1, 1], [2, 2] }), Sorted(test.KClosest([[1, 1], [2, 2]], 2))); // All of them
        Assert.Equal(Sorted(new int[][] { [0, 1] }), Sorted(test.KClosest([[-10, 0], [0, 1], [5, 5]], 1)));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[][] { [3, 3] }), Sorted(test.KClosest([[0, 5], [3, 3]], 1))); // 3 + 3 is more than 5, but it is still closer
        Assert.Equal(Sorted(new int[][] { [0, 4] }), Sorted(test.KClosest([[0, 4], [3, 3]], 1))); // 3 is less than 4, but it is further away
        Assert.Equal(Sorted(new int[][] { [-9999, -9999], [1, -1] }), Sorted(test.KClosest([[10000, 10000], [-9999, -9999], [1, -1]], 2)));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 10,000 points, the most LeetCode allows, from furthest to closest
        int[][] points = Enumerable.Range(0, 10000).Select(i => new int[] { 9999 - i, 0 }).ToArray();
        Assert.Equal(Sorted(new int[][] { [0, 0], [1, 0], [2, 0] }), Sorted(test.KClosest(points, 3)));
    }
}
