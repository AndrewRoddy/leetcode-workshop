using Xunit;

public class Tests
{
    // Decimals can be off by a tiny amount
    private static bool IsClose(double a, double b)
    {
        return Math.Abs(a - b) < 1e-5;
    }

    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new double[] { 3.0, 14.5, 11.0 }, test.AverageOfLevels(Tree.Make([3, 9, 20, null, null, 15, 7])), IsClose);
        Assert.Equal(new double[] { 3.0, 14.5, 11.0 }, test.AverageOfLevels(Tree.Make([3, 9, 20, 15, 7])), IsClose);
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new double[] { 5.0 }, test.AverageOfLevels(Tree.Make([5])), IsClose);
        Assert.Equal(new double[] { 1.0, -1.5 }, test.AverageOfLevels(Tree.Make([1, -1, -2])), IsClose);
        Assert.Equal(new double[] { 1.0, 2147483647.0 }, test.AverageOfLevels(Tree.Make([1, 2147483647, 2147483647])), IsClose); // The sum doesn't fit in 32 bits
    }

    [Fact]
    public void Big()
    {
        // A full tree with 13 levels and 8191 nodes, close to LeetCode's limit of 10000
        // Each level goes from its first number to one less than double that, like 4 to 7
        var test = new Solution();
        var counting = Enumerable.Range(1, 8191).Select(i => (int?)i).ToArray();
        var averages = Enumerable.Range(0, 13).Select(level => Math.Pow(2, level)).Select(first => (first + first * 2 - 1) / 2);
        Assert.Equal(averages, test.AverageOfLevels(Tree.Make(counting)), IsClose);

        // The biggest and smallest values allowed, which need more than 32 bits to add up
        var biggest = Enumerable.Repeat((int?)int.MaxValue, 8191).ToArray();
        var smallest = Enumerable.Repeat((int?)int.MinValue, 8191).ToArray();
        Assert.Equal(Enumerable.Repeat(2147483647.0, 13), test.AverageOfLevels(Tree.Make(biggest)), IsClose);
        Assert.Equal(Enumerable.Repeat(-2147483648.0, 13), test.AverageOfLevels(Tree.Make(smallest)), IsClose);
    }
}
