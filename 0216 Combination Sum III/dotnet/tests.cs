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
        Assert.Equal(Sorted(new int[][] { [1, 2, 4] }), Sorted(test.CombinationSum3(3, 7)));
        Assert.Equal(Sorted(new int[][] { [1, 2, 6], [1, 3, 5], [2, 3, 4] }), Sorted(test.CombinationSum3(3, 9)));
        Assert.Equal(Sorted(new int[][] { }), Sorted(test.CombinationSum3(4, 1)));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[][] { [1, 2, 3, 4, 5, 6, 7, 8, 9] }), Sorted(test.CombinationSum3(9, 45))); // Uses every number
        Assert.Equal(Sorted(new int[][] { }), Sorted(test.CombinationSum3(2, 18))); // Can't use 9 twice
        Assert.Equal(Sorted(new int[][] { [8, 9] }), Sorted(test.CombinationSum3(2, 17)));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[][] { [1, 2, 3, 4] }), Sorted(test.CombinationSum3(4, 10))); // The smallest four
        Assert.Equal(Sorted(new int[][] { [1, 5, 9], [1, 6, 8], [2, 4, 9], [2, 5, 8], [2, 6, 7], [3, 4, 8], [3, 5, 7], [4, 5, 6] }), Sorted(test.CombinationSum3(3, 15)));
        Assert.Equal(Sorted(new int[][] { [1, 2, 3, 4, 5, 6, 7, 8] }), Sorted(test.CombinationSum3(8, 36)));
        Assert.Equal(Sorted(new int[][] { [1, 2] }), Sorted(test.CombinationSum3(2, 3)));
        Assert.Equal(Sorted(new int[][] { }), Sorted(test.CombinationSum3(9, 44)));
    }
}
