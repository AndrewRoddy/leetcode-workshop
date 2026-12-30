using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(2, test.SearchInsert([1, 3, 5, 6], 5));
        Assert.Equal(1, test.SearchInsert([1, 3, 5, 6], 2));
        Assert.Equal(4, test.SearchInsert([1, 3, 5, 6], 7));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.SearchInsert([1, 3, 5, 6], 0)); // At the start
        Assert.Equal(0, test.SearchInsert([1], 1));
        Assert.Equal(1, test.SearchInsert([1], 2));
        Assert.Equal(3, test.SearchInsert([-5, -2, 0, 4, 9], 4));
    }
}
