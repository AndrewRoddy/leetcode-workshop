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
        Assert.Equal(Sorted(new int[][] { [0, 1, 3], [0, 2, 3] }), Sorted(test.AllPathsSourceTarget([[1, 2], [3], [3], []])));
        Assert.Equal(Sorted(new int[][] { [0, 4], [0, 3, 4], [0, 1, 3, 4], [0, 1, 2, 3, 4], [0, 1, 4] }), Sorted(test.AllPathsSourceTarget([[4, 3, 1], [3, 2, 4], [3], [4], []])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[][] { [0, 1] }), Sorted(test.AllPathsSourceTarget([[1], []])));
        Assert.Equal(Sorted(new int[][] { }), Sorted(test.AllPathsSourceTarget([[1], [], []]))); // Can't reach the end
        Assert.Equal(Sorted(new int[][] { [0, 1, 2, 3], [0, 2, 3], [0, 3] }), Sorted(test.AllPathsSourceTarget([[1, 2, 3], [2], [3], []])));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[][] { [0, 2] }), Sorted(test.AllPathsSourceTarget([[2], [], [1]]))); // The path ends at 2, even though 2 leads to 1
        Assert.Equal(Sorted(new int[][] { [0, 2] }), Sorted(test.AllPathsSourceTarget([[2], [2], []])));
        Assert.Equal(Sorted(new int[][] { [0, 1, 3, 4], [0, 2, 3, 4] }), Sorted(test.AllPathsSourceTarget([[1, 2], [3], [3], [4], []])));
    }
}
