using Xunit;

public class Tests
{
    // The answer can be in any order, so check the indexes instead of comparing exactly
    private static bool IsValid(int[] nums, int target)
    {
        int[] result = new Solution().TwoSum([.. nums], target);
        return result.Length == 2
            && result[0] != result[1]
            && result.All(i => i >= 0 && i < nums.Length)
            && nums[result[0]] + nums[result[1]] == target;
    }

    [Fact]
    public void Examples()
    {
        Assert.True(IsValid([2, 7, 11, 15], 9));
        Assert.True(IsValid([3, 2, 4], 6)); // Can't use the 3 twice
        Assert.True(IsValid([3, 3], 6));
    }

    [Fact]
    public void NegativesAndZeros()
    {
        Assert.True(IsValid([-1, -2, -3, -4, -5], -8));
        Assert.True(IsValid([0, 4, 3, 0], 0));
    }

    [Fact]
    public void MoreEdges()
    {
        Assert.True(IsValid([1000000000, 3, -1000000000, 5], 0));
        Assert.True(IsValid([5, 1, 2, 5], 10)); // The same number at both ends
    }

    [Fact]
    public void Biggest()
    {
        // 10,000 numbers, the most LeetCode allows. Only the last two work
        int[] nums = Enumerable.Range(0, 10000).Select(i => i * 2).ToArray();
        Assert.True(IsValid(nums, 39994));
    }
}
