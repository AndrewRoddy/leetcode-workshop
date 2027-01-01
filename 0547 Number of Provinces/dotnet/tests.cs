using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(2, test.FindCircleNum([[1, 1, 0], [1, 1, 0], [0, 0, 1]]));
        Assert.Equal(3, test.FindCircleNum([[1, 0, 0], [0, 1, 0], [0, 0, 1]]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.FindCircleNum([[1]]));
        Assert.Equal(1, test.FindCircleNum([[1, 0, 0, 1], [0, 1, 1, 0], [0, 1, 1, 1], [1, 0, 1, 1]])); // 0 reaches 1 through 3 and 2
        Assert.Equal(1, test.FindCircleNum([[1, 1], [1, 1]]));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(2, test.FindCircleNum([[1, 0, 1], [0, 1, 0], [1, 0, 1]]));
        Assert.Equal(2, test.FindCircleNum([[1, 1, 0, 0], [1, 1, 0, 0], [0, 0, 1, 1], [0, 0, 1, 1]]));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 200 cities, the most LeetCode allows. None are connected
        int[][] isConnected = Enumerable.Range(0, 200).Select(row => Enumerable.Range(0, 200).Select(column => row == column ? 1 : 0).ToArray()).ToArray();
        Assert.Equal(200, test.FindCircleNum(isConnected));
    }

    [Fact]
    public void BiggestLine()
    {
        var test = new Solution();
        // Each city is only connected to the ones next to it
        int[][] isConnected = Enumerable.Range(0, 200).Select(row => Enumerable.Range(0, 200).Select(column => row - column < 2 && column - row < 2 ? 1 : 0).ToArray()).ToArray();
        Assert.Equal(1, test.FindCircleNum(isConnected));
    }
}
