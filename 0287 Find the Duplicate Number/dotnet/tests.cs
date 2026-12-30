using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(2, test.FindDuplicate([1, 3, 4, 2, 2]));
        Assert.Equal(3, test.FindDuplicate([3, 1, 3, 4, 2]));
        Assert.Equal(3, test.FindDuplicate([3, 3, 3, 3, 3]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.FindDuplicate([1, 1]));
        Assert.Equal(9, test.FindDuplicate([2, 5, 9, 6, 9, 3, 8, 9, 7, 1]));
        Assert.Equal(4, test.FindDuplicate([4, 1, 2, 4, 3])); // At both ends
    }
}
