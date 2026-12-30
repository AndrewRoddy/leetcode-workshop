using Xunit;

public class Tests
{
    // The answer can be in any order, so sort before comparing
    private static IEnumerable<T> Sorted<T>(IEnumerable<T> items)
    {
        return items.Order();
    }

    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[] { 2, 2 }), Sorted(test.Intersect([1, 2, 2, 1], [2, 2])));
        Assert.Equal(Sorted(new int[] { 4, 9 }), Sorted(test.Intersect([4, 9, 5], [9, 4, 9, 8, 4])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[] { }), Sorted(test.Intersect([1], [2])));
        Assert.Equal(Sorted(new int[] { 3 }), Sorted(test.Intersect([3], [3])));
        Assert.Equal(Sorted(new int[] { 1, 1 }), Sorted(test.Intersect([1, 1, 1], [1, 1])));
        Assert.Equal(Sorted(new int[] { 2, 10, 10 }), Sorted(test.Intersect([10, 2, 10], [10, 10, 2])));
    }
}
