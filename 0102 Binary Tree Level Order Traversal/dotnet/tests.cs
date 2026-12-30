using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[][] { [3], [9, 20], [15, 7] }, test.LevelOrder(Tree.Make([3, 9, 20, null, null, 15, 7])));
        Assert.Equal(new int[][] { [1] }, test.LevelOrder(Tree.Make([1])));
        Assert.Equal(new int[][] { }, test.LevelOrder(Tree.Make([])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[][] { [1], [2, 3], [4, 5] }, test.LevelOrder(Tree.Make([1, 2, 3, 4, null, null, 5]))); // 4 and 5 have different parents
        Assert.Equal(new int[][] { [1], [2], [3] }, test.LevelOrder(Tree.Make([1, null, 2, null, 3])));
    }
}
