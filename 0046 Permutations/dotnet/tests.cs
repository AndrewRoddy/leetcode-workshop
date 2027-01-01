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
        Assert.Equal(Sorted(new int[][] { [1, 2, 3], [1, 3, 2], [2, 1, 3], [2, 3, 1], [3, 1, 2], [3, 2, 1] }), Sorted(test.Permute([1, 2, 3])));
        Assert.Equal(Sorted(new int[][] { [0, 1], [1, 0] }), Sorted(test.Permute([0, 1])));
        Assert.Equal(Sorted(new int[][] { [1] }), Sorted(test.Permute([1])));
    }

    [Fact]
    public void Negatives()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[][] { [-1, 5], [5, -1] }), Sorted(test.Permute([-1, 5])));
        Assert.Equal(Sorted(new int[][] { [0, -1, 1], [0, 1, -1], [-1, 0, 1], [-1, 1, 0], [1, 0, -1], [1, -1, 0] }), Sorted(test.Permute([0, -1, 1])));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[][] { [1, 2, 3, 4], [1, 2, 4, 3], [1, 3, 2, 4], [1, 3, 4, 2], [1, 4, 2, 3], [1, 4, 3, 2], [2, 1, 3, 4], [2, 1, 4, 3], [2, 3, 1, 4], [2, 3, 4, 1], [2, 4, 1, 3], [2, 4, 3, 1], [3, 1, 2, 4], [3, 1, 4, 2], [3, 2, 1, 4], [3, 2, 4, 1], [3, 4, 1, 2], [3, 4, 2, 1], [4, 1, 2, 3], [4, 1, 3, 2], [4, 2, 1, 3], [4, 2, 3, 1], [4, 3, 1, 2], [4, 3, 2, 1] }), Sorted(test.Permute([1, 2, 3, 4])));
    }
}
