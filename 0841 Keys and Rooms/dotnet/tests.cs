using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(test.CanVisitAllRooms([[1], [2], [3], []]));
        Assert.False(test.CanVisitAllRooms([[1, 3], [3, 0, 1], [2], [0]]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.False(test.CanVisitAllRooms([[], []]));
        Assert.True(test.CanVisitAllRooms([[1], [0]]));
        Assert.True(test.CanVisitAllRooms([[3], [], [1], [2]]));
        Assert.False(test.CanVisitAllRooms([[1], [0], [3], [2]])); // 2 and 3 only open each other
    }
}
