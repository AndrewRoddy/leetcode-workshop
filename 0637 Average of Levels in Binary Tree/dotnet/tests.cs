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
}
