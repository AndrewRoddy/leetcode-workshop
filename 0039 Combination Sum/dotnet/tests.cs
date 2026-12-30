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
}
