using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(test.MergeTriplets([[2, 5, 3], [1, 8, 4], [1, 7, 5]], [2, 7, 5]));
        Assert.False(test.MergeTriplets([[3, 4, 5], [4, 5, 6]], [3, 2, 5]));
        Assert.True(test.MergeTriplets([[2, 5, 3], [2, 3, 4], [1, 2, 5], [5, 2, 3]], [5, 5, 5]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.True(test.MergeTriplets([[1, 2, 3]], [1, 2, 3])); // Already there
        Assert.False(test.MergeTriplets([[1, 2, 3]], [3, 2, 1]));
        Assert.False(test.MergeTriplets([[5, 1, 9], [1, 5, 1], [1, 1, 5]], [5, 5, 5])); // The only 5 in front comes with a 9
    }
}
