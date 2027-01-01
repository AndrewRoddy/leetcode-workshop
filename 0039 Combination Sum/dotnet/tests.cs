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
        Assert.Equal(Sorted(new int[][] { [2, 2, 3], [7] }), Sorted(test.CombinationSum([2, 3, 6, 7], 7)));
        Assert.Equal(Sorted(new int[][] { [2, 2, 2, 2], [2, 3, 3], [3, 5] }), Sorted(test.CombinationSum([2, 3, 5], 8)));
        Assert.Equal(Sorted(new int[][] { }), Sorted(test.CombinationSum([2], 1)));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[][] { [5] }), Sorted(test.CombinationSum([5], 5)));
        Assert.Equal(Sorted(new int[][] { [2, 2, 3], [7] }), Sorted(test.CombinationSum([7, 3, 2], 7))); // The candidates aren't always sorted
        Assert.Equal(Sorted(new int[][] { }), Sorted(test.CombinationSum([4, 6], 9)));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[][] { [3, 4, 4], [3, 8], [4, 7] }), Sorted(test.CombinationSum([8, 7, 4, 3], 11)));
        Assert.Equal(Sorted(new int[][] { [2, 2, 2, 2], [2, 2, 4], [4, 4] }), Sorted(test.CombinationSum([2, 4], 8)));
        Assert.Equal(Sorted(new int[][] { [40] }), Sorted(test.CombinationSum([40], 40)));
        Assert.Equal(Sorted(new int[][] { [3, 3, 5], [3, 8] }), Sorted(test.CombinationSum([3, 5, 8], 11)));
    }

    [Fact]
    public void LongAnswer()
    {
        var test = new Solution();
        // The only answer uses the 2 twenty times
        Assert.Equal(Sorted(new int[][] { [2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2] }), Sorted(test.CombinationSum([2, 39], 40)));
    }
}
