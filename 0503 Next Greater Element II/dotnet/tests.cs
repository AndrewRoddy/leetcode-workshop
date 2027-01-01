using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 2, -1, 2 }, test.NextGreaterElements([1, 2, 1]));
        Assert.Equal(new int[] { 2, 3, 4, -1, 4 }, test.NextGreaterElements([1, 2, 3, 4, 3]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { -1 }, test.NextGreaterElements([5]));
        Assert.Equal(new int[] { -1, -1, -1 }, test.NextGreaterElements([3, 3, 3]));
        Assert.Equal(new int[] { -1, 5, 5, 5, 5 }, test.NextGreaterElements([5, 4, 3, 2, 1]));
        Assert.Equal(new int[] { -1, -1 }, test.NextGreaterElements([-2, -1])); // The first answer really is the number -1
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 2, 3, -1, 3, 2 }, test.NextGreaterElements([1, 2, 3, 2, 1]));
        Assert.Equal(new int[] { 8, -1, 8, 2, 3 }, test.NextGreaterElements([3, 8, 4, 1, 2])); // The 2 wraps around to the 3
        Assert.Equal(new int[] { -1, 1000000000 }, test.NextGreaterElements([1000000000, -1000000000]));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 10,000 numbers, the most LeetCode allows. All but the first wrap around
        int[] nums = Enumerable.Range(0, 10000).Select(i => 10000 - i).ToArray();
        int[] expected = Enumerable.Range(0, 10000).Select(i => i == 0 ? -1 : 10000).ToArray();
        Assert.Equal(expected, test.NextGreaterElements(nums));
    }
}
