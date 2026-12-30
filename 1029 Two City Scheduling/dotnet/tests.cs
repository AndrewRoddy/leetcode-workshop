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
}
