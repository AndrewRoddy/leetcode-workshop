using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(2, test.FindDuplicate([1, 3, 4, 2, 2]));
        Assert.Equal(3, test.FindDuplicate([3, 1, 3, 4, 2]));
        Assert.Equal(3, test.FindDuplicate([3, 3, 3, 3, 3]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.FindDuplicate([1, 1]));
        Assert.Equal(9, test.FindDuplicate([2, 5, 9, 6, 9, 3, 8, 9, 7, 1]));
        Assert.Equal(4, test.FindDuplicate([4, 1, 2, 4, 3])); // At both ends
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(2, test.FindDuplicate([2, 2, 2, 2, 2]));
        Assert.Equal(4, test.FindDuplicate([1, 2, 3, 4, 4]));
        Assert.Equal(4, test.FindDuplicate([1, 4, 4, 2, 4])); // 3 is missing
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 100,001 numbers, the most LeetCode allows. Only the last one is a repeat
        // Comparing every pair takes billions of steps
        int[] nums = Enumerable.Range(0, 100001).Select(i => i < 100000 ? i + 1 : 77777).ToArray();
        Assert.Equal(77777, test.FindDuplicate(nums));
    }
}
