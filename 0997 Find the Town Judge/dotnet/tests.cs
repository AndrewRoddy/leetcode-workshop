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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(-1, test.FindJudge(4, [[1, 2], [3, 2]])); // 4 doesn't trust anyone, but 4 isn't trusted either
        Assert.Equal(-1, test.FindJudge(3, [[1, 2], [3, 2], [2, 1]])); // Everyone trusts 2, but 2 trusts 1
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 1000 people, the most LeetCode allows. Everyone trusts the last one
        int[][] trust = Enumerable.Range(0, 999).Select(i => new int[] { i + 1, 1000 }).ToArray();
        Assert.Equal(1000, test.FindJudge(1000, trust));
    }
}
