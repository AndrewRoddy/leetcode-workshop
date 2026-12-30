using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(1, test.MakeConnected(4, [[0, 1], [0, 2], [1, 2]]));
        Assert.Equal(2, test.MakeConnected(6, [[0, 1], [0, 2], [0, 3], [1, 2], [1, 3]]));
        Assert.Equal(-1, test.MakeConnected(6, [[0, 1], [0, 2], [0, 3], [1, 2]]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.MakeConnected(2, [[0, 1]])); // Already connected
        Assert.Equal(0, test.MakeConnected(5, [[0, 1], [0, 2], [3, 4], [2, 3]]));
        Assert.Equal(-1, test.MakeConnected(3, [[0, 1]]));
    }
}
