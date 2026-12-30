using Xunit;

public class Tests
{
    // Returns nums after it was changed in place
    private static int[] Run(int[] nums)
    {
        new Solution().MoveZeroes(nums);
        return nums;
    }

    [Fact]
    public void Examples()
    {
        Assert.Equal(new int[] { 1, 3, 12, 0, 0 }, Run([0, 1, 0, 3, 12]));
        Assert.Equal(new int[] { 0 }, Run([0]));
    }

    [Fact]
    public void Edges()
    {
        Assert.Equal(new int[] { 1, 2, 3 }, Run([1, 2, 3]));
        Assert.Equal(new int[] { 1, 0, 0 }, Run([0, 0, 1]));
        Assert.Equal(new int[] { 4, 0 }, Run([4, 0]));
        Assert.Equal(new int[] { -1, -2, -1, 0, 0 }, Run([-1, 0, -2, 0, -1]));
    }
}
