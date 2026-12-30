using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 2, -1, 2 }, test.NextGreaterElements([1, 2, 1]));
        Assert.Equal(new int[] { 2, 3, 4, -1, 4 }, test.NextGreaterElements([1, 2, 3, 4, 3]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { -1 }, test.NextGreaterElements([5]));
        Assert.Equal(new int[] { -1, -1, -1 }, test.NextGreaterElements([3, 3, 3]));
        Assert.Equal(new int[] { -1, 5, 5, 5, 5 }, test.NextGreaterElements([5, 4, 3, 2, 1]));
        Assert.Equal(new int[] { -1, -1 }, test.NextGreaterElements([-2, -1])); // The first answer really is the number -1
    }
}
