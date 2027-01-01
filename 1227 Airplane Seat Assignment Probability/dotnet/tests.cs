using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(1.0, test.NthPersonGetsNthSeat(1), 5);
        Assert.Equal(0.5, test.NthPersonGetsNthSeat(2), 5);
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0.5, test.NthPersonGetsNthSeat(3), 5);
        Assert.Equal(0.5, test.NthPersonGetsNthSeat(100000), 5);
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(0.5, test.NthPersonGetsNthSeat(10), 5);
        Assert.Equal(0.5, test.NthPersonGetsNthSeat(99999), 5);
    }
}
