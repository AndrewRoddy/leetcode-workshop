using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(110, test.TwoCitySchedCost([[10, 20], [30, 200], [400, 50], [30, 20]]));
        Assert.Equal(1859, test.TwoCitySchedCost([[259, 770], [448, 54], [926, 667], [184, 139], [840, 118], [577, 469]]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(4, test.TwoCitySchedCost([[1, 100], [2, 3]])); // Both prefer A, but one has to go to B
        Assert.Equal(10, test.TwoCitySchedCost([[5, 5], [5, 5]]));
        Assert.Equal(3086, test.TwoCitySchedCost([[515, 563], [451, 713], [537, 709], [343, 819], [855, 779], [457, 60], [650, 359], [631, 42]]));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(3, test.TwoCitySchedCost([[1, 2], [1, 1000]])); // Cheapest for both is A, so give it to the one who saves more
        Assert.Equal(23, test.TwoCitySchedCost([[10, 1], [10, 2], [10, 3], [10, 4]]));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 100 people, the most LeetCode allows. 2 * (1 + 2 + ... + 50)
        int[][] costs = Enumerable.Range(0, 100).Select(i => new int[] { i + 1, 100 - i }).ToArray();
        Assert.Equal(2550, test.TwoCitySchedCost(costs));
    }
}
