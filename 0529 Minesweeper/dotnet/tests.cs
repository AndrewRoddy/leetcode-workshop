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
}
