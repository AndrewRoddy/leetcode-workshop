using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(2, test.CountComponents(5, [[0, 1], [1, 2], [3, 4]]));
        Assert.Equal(1, test.CountComponents(5, [[0, 1], [1, 2], [2, 3], [3, 4]]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(3, test.CountComponents(4, [[2, 3]]));
        Assert.Equal(1, test.CountComponents(3, [[0, 1], [0, 2], [1, 2]])); // A loop
        Assert.Equal(1, test.CountComponents(4, [[0, 1], [2, 3], [1, 2]])); // The last edge joins two groups
    }
}
