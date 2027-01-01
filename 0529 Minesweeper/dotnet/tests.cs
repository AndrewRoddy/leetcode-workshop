using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new char[][] { ['B', '1', 'E', '1', 'B'], ['B', '1', 'M', '1', 'B'], ['B', '1', '1', '1', 'B'], ['B', 'B', 'B', 'B', 'B'] }, test.UpdateBoard([['E', 'E', 'E', 'E', 'E'], ['E', 'E', 'M', 'E', 'E'], ['E', 'E', 'E', 'E', 'E'], ['E', 'E', 'E', 'E', 'E']], [3, 0]));
        Assert.Equal(new char[][] { ['B', '1', 'E', '1', 'B'], ['B', '1', 'X', '1', 'B'], ['B', '1', '1', '1', 'B'], ['B', 'B', 'B', 'B', 'B'] }, test.UpdateBoard([['B', '1', 'E', '1', 'B'], ['B', '1', 'M', '1', 'B'], ['B', '1', '1', '1', 'B'], ['B', 'B', 'B', 'B', 'B']], [1, 2]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new char[][] { ['B'] }, test.UpdateBoard([['E']], [0, 0]));
        Assert.Equal(new char[][] { ['X'] }, test.UpdateBoard([['M']], [0, 0]));
        Assert.Equal(new char[][] { ['M', '2'], ['E', 'M'] }, test.UpdateBoard([['M', 'E'], ['E', 'M']], [0, 1])); // Next to a mine, so nothing else is revealed
        Assert.Equal(new char[][] { ['M', 'M', 'M'], ['M', '8', 'M'], ['M', 'M', 'M'] }, test.UpdateBoard([['M', 'M', 'M'], ['M', 'E', 'M'], ['M', 'M', 'M']], [1, 1]));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new char[][] { ['B', 'B', 'B'], ['B', '1', '1'], ['B', '1', 'M'] }, test.UpdateBoard([['E', 'E', 'E'], ['E', 'E', 'E'], ['E', 'E', 'M']], [0, 0])); // A mine on the corner counts
        Assert.Equal(new char[][] { ['1', 'M', 'E'] }, test.UpdateBoard([['E', 'M', 'E']], [0, 0]));
        Assert.Equal(new char[][] { ['B', '1', 'M', 'E', 'E'] }, test.UpdateBoard([['E', 'E', 'M', 'E', 'E']], [0, 0])); // Can't get past the mine
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 50 by 50, the most LeetCode allows. No mines, so everything is revealed
        char[][] board = Enumerable.Range(0, 50).Select(_ => Enumerable.Repeat('E', 50).ToArray()).ToArray();
        char[][] expected = Enumerable.Range(0, 50).Select(_ => Enumerable.Repeat('B', 50).ToArray()).ToArray();
        Assert.Equal(expected, test.UpdateBoard(board, [25, 25]));
    }
}
