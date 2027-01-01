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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(Sorted(new int[] { 2, 3 }), Sorted(test.Intersect([1, 2, 2, 3], [2, 3, 3])));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 1000 numbers each, the most LeetCode allows, in opposite orders
        int[] nums1 = Enumerable.Range(0, 1000).ToArray();
        int[] nums2 = Enumerable.Range(0, 1000).Select(i => 999 - i).ToArray();
        int[] expected = Enumerable.Range(0, 1000).ToArray();
        Assert.Equal(Sorted(expected), Sorted(test.Intersect(nums1, nums2)));
    }

    [Fact]
    public void ManyRepeats()
    {
        var test = new Solution();
        // 100 of each digit, and 50 of each digit up to 4
        int[] nums1 = Enumerable.Range(0, 1000).Select(i => i % 10).ToArray();
        int[] nums2 = Enumerable.Range(0, 250).Select(i => i % 5).ToArray();
        int[] expected = Enumerable.Range(0, 250).Select(i => i / 50).ToArray();
        Assert.Equal(Sorted(expected), Sorted(test.Intersect(nums1, nums2)));
    }
}
