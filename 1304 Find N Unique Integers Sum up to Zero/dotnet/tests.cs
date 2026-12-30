using Xunit;

public class Tests
{
    [Fact]
    public void EveryN()
    {
        // Any answer works as long as it is n unique integers that sum to zero
        // 1 to 1000 is every input LeetCode allows
        var test = new Solution();
        for (int n = 1; n <= 1000; n++)
        {
            int[] result = test.SumZero(n);
            Assert.True(result.Length == n, $"Wrong length for n = {n}");
            Assert.True(result.Distinct().Count() == n, $"Repeated number for n = {n}");
            Assert.True(result.Sum() == 0, $"Wrong sum for n = {n}");
        }
    }
}
