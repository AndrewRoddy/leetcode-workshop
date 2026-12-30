using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(2, test.FindJudge(2, [[1, 2]]));
        Assert.Equal(3, test.FindJudge(3, [[1, 3], [2, 3]]));
        Assert.Equal(-1, test.FindJudge(3, [[1, 3], [2, 3], [3, 1]]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.FindJudge(1, [])); // Nobody else has to trust them
        Assert.Equal(-1, test.FindJudge(2, []));
        Assert.Equal(-1, test.FindJudge(3, [[1, 2], [2, 3]]));
        Assert.Equal(3, test.FindJudge(4, [[1, 3], [1, 4], [2, 3], [2, 4], [4, 3]]));
    }
}
