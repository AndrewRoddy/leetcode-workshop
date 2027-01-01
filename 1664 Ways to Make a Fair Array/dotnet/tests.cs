using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(1, test.WaysToMakeFair([2, 1, 6, 4]));
        Assert.Equal(3, test.WaysToMakeFair([1, 1, 1]));
        Assert.Equal(0, test.WaysToMakeFair([1, 2, 3]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.WaysToMakeFair([5])); // An empty array is fair
        Assert.Equal(0, test.WaysToMakeFair([3, 4]));
        Assert.Equal(2, test.WaysToMakeFair([4, 1, 1, 2, 5, 1, 5, 4]));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(0, test.WaysToMakeFair([1, 1]));
        Assert.Equal(5, test.WaysToMakeFair([2, 2, 2, 2, 2]));
        Assert.Equal(1, test.WaysToMakeFair([1, 2, 1, 2, 1]));
        Assert.Equal(0, test.WaysToMakeFair([6, 1, 7, 4, 1]));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // Almost 100,000 numbers, the most LeetCode allows. Any one of them can go
        // Adding everything up again for each one takes billions of steps
        int[] nums = Enumerable.Range(0, 99999).Select(i => 5).ToArray();
        Assert.Equal(99999, test.WaysToMakeFair(nums));
    }
}
