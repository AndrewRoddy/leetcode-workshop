using Xunit;

public class Tests
{
    [Fact]
    public void EveryN()
    {
        // Any answer works as long as both are positive, have no zeros, and sum to n
        // 2 to 10000 is every input LeetCode allows
        var test = new Solution();
        for (int n = 2; n <= 10000; n++)
        {
            int[] result = test.GetNoZeroIntegers(n);
            Assert.True(result.Length == 2, $"Wrong length for n = {n}");
            Assert.True(result[0] > 0 && result[1] > 0, $"Not positive for n = {n}");
            Assert.True(!$"{result[0]}{result[1]}".Contains('0'), $"Has a zero for n = {n}");
            Assert.True(result[0] + result[1] == n, $"Wrong sum for n = {n}");
        }
    }
}
