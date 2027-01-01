using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(5, test.PeopleAwareOfSecret(6, 2, 4));
        Assert.Equal(6, test.PeopleAwareOfSecret(4, 1, 3));
    }

    [Fact]
    public void ShareOnce()
    {
        // Everyone shares once then forgets, so only the newest two people know
        Assert.Equal(2, new Solution().PeopleAwareOfSecret(5, 1, 2));
    }

    [Fact]
    public void NobodyForgets()
    {
        // Nobody forgets in time, so it doubles every day: 2^(n-1) % (10^9 + 7)
        long expected = 1;
        for (int day = 2; day <= 1000; day++) expected = expected * 2 % 1_000_000_007;
        Assert.Equal(expected, new Solution().PeopleAwareOfSecret(1000, 1, 1000));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(2, test.PeopleAwareOfSecret(2, 1, 2));
        Assert.Equal(5, test.PeopleAwareOfSecret(10, 3, 5));
        Assert.Equal(501, test.PeopleAwareOfSecret(1000, 500, 1000));
        Assert.Equal(2, test.PeopleAwareOfSecret(1000, 1, 2));
    }
}
