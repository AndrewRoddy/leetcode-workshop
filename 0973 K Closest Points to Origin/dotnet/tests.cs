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
}
