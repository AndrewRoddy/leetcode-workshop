using Xunit;

public class Tests
{
    // The answer can be in any order, inside and out, so sort before comparing
    private static IEnumerable<string> Sorted<T>(IEnumerable<IEnumerable<T>> groups)
    {
        return groups.Select(group => string.Join(",", group.Order())).Order(StringComparer.Ordinal);
    }

    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[][] { [1, 2], [1, 3], [1, 4], [2, 3], [2, 4], [3, 4] }), Sorted(test.Combine(4, 2)));
        Assert.Equal(Sorted(new int[][] { [1] }), Sorted(test.Combine(1, 1)));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[][] { [1, 2, 3] }), Sorted(test.Combine(3, 3)));
        Assert.Equal(Sorted(new int[][] { [1], [2], [3] }), Sorted(test.Combine(3, 1)));
        Assert.Equal(Sorted(new int[][] { [1, 2, 3, 4], [1, 2, 3, 5], [1, 2, 4, 5], [1, 3, 4, 5], [2, 3, 4, 5] }), Sorted(test.Combine(5, 4)));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[][] { [1], [2] }), Sorted(test.Combine(2, 1)));
        Assert.Equal(Sorted(new int[][] { [1, 2, 3, 4, 5], [1, 2, 3, 4, 6], [1, 2, 3, 5, 6], [1, 2, 4, 5, 6], [1, 3, 4, 5, 6], [2, 3, 4, 5, 6] }), Sorted(test.Combine(6, 5)));
        Assert.Equal(Sorted(new int[][] { [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20] }), Sorted(test.Combine(20, 20))); // All of them
        Assert.Equal(Sorted(new int[][] { [1], [2], [3], [4], [5], [6], [7], [8], [9], [10], [11], [12], [13], [14], [15], [16], [17], [18], [19], [20] }), Sorted(test.Combine(20, 1)));
    }
}
