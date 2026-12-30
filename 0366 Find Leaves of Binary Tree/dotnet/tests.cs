using Xunit;

public class Tests
{
    // Each group can be in any order, so sort before comparing
    private static IEnumerable<string> Sorted<T>(IEnumerable<IEnumerable<T>> groups)
    {
        return groups.Select(group => string.Join(",", group.Order()));
    }

    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[][] { [4, 5, 3], [2], [1] }), Sorted(test.FindLeaves(Tree.Make([1, 2, 3, 4, 5]))));
        Assert.Equal(Sorted(new int[][] { [1] }), Sorted(test.FindLeaves(Tree.Make([1]))));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[][] { [3], [2], [1] }), Sorted(test.FindLeaves(Tree.Make([1, 2, null, 3]))));
        Assert.Equal(Sorted(new int[][] { [2, 3], [1] }), Sorted(test.FindLeaves(Tree.Make([1, 2, 3]))));
        Assert.Equal(Sorted(new int[][] { [5, 3], [4], [2], [1] }), Sorted(test.FindLeaves(Tree.Make([1, 2, 3, null, 4, null, null, 5]))));
    }
}
