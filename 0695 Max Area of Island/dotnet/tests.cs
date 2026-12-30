using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(3, test.MaxAreaOfIsland([[1, 1, 0], [0, 1, 0], [0, 0, 1]]));
        Assert.Equal(0, test.MaxAreaOfIsland([[0, 0, 0, 0, 0, 0, 0, 0]]));
    }

    [Fact]
    public void LeetcodeExample()
    {
        var test = new Solution();
        Assert.Equal(6, test.MaxAreaOfIsland([[0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0], [0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0], [0, 1, 1, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0], [0, 1, 0, 0, 1, 1, 0, 0, 1, 0, 1, 0, 0], [0, 1, 0, 0, 1, 1, 0, 0, 1, 1, 1, 0, 0], [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0], [0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0], [0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0]]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.MaxAreaOfIsland([[1]]));
        Assert.Equal(4, test.MaxAreaOfIsland([[1, 1], [1, 1]]));
        Assert.Equal(8, test.MaxAreaOfIsland([[1, 1, 1], [1, 0, 1], [1, 1, 1]])); // A ring
    }
}
