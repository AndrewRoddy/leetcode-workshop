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
}
