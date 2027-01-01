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
        Assert.Equal(new double[] { 6.0, 0.5, -1.0, 1.0, -1.0 }, test.CalcEquation([["a", "b"], ["b", "c"]], [2.0, 3.0], [["a", "c"], ["b", "a"], ["a", "e"], ["a", "a"], ["x", "x"]]), IsClose);
        Assert.Equal(new double[] { 3.75, 0.4, 5.0, 0.2 }, test.CalcEquation([["a", "b"], ["b", "c"], ["bc", "cd"]], [1.5, 2.5, 5.0], [["a", "c"], ["c", "b"], ["bc", "cd"], ["cd", "bc"]]), IsClose);
        Assert.Equal(new double[] { 0.5, 2.0, -1.0, -1.0 }, test.CalcEquation([["a", "b"]], [0.5], [["a", "b"], ["b", "a"], ["a", "c"], ["x", "y"]]), IsClose);
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new double[] { -1.0, 0.25 }, test.CalcEquation([["a", "b"], ["c", "d"]], [2.0, 4.0], [["a", "d"], ["d", "c"]]), IsClose); // Two groups that never meet
        Assert.Equal(new double[] { 4.0, 0.25 }, test.CalcEquation([["a", "b"], ["c", "b"], ["c", "d"]], [2.0, 4.0, 8.0], [["a", "d"], ["d", "a"]]), IsClose);
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new double[] { 16.0, 0.0625, 4.0 }, test.CalcEquation([["a", "b"], ["b", "c"], ["c", "d"], ["d", "e"]], [2.0, 2.0, 2.0, 2.0], [["a", "e"], ["e", "a"], ["b", "d"]]), IsClose); // Four steps
        Assert.Equal(new double[] { 1.0, -1.0 }, test.CalcEquation([["a", "b"]], [4.0], [["b", "b"], ["c", "c"]]), IsClose); // Only a known name divided by itself is 1
        Assert.Equal(new double[] { 4.0, 0.25 }, test.CalcEquation([["a", "b"], ["a", "c"]], [2.0, 8.0], [["b", "c"], ["c", "b"]]), IsClose); // Has to go through a
    }
}
