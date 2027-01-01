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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.True(test.CanVisitAllRooms([[2], [], [1]]));
        Assert.True(test.CanVisitAllRooms([[1, 2], [], []]));
        Assert.False(test.CanVisitAllRooms([[1], [], [1]])); // Nobody has the key to 2
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 1000 rooms, the most LeetCode allows. Each has the key to the next one
        int[][] rooms = Enumerable.Range(0, 1000).Select(i => new int[] { (i + 1) % 1000 }).ToArray();
        Assert.True(test.CanVisitAllRooms(rooms));
    }

    [Fact]
    public void LastRoomLocked()
    {
        var test = new Solution();
        // The keys loop back before reaching the last room
        int[][] rooms = Enumerable.Range(0, 1000).Select(i => new int[] { (i + 1) % 999 }).ToArray();
        Assert.False(test.CanVisitAllRooms(rooms));
    }
}
