using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(25, test.SumNumbers(Tree.Make([1, 2, 3])));
        Assert.Equal(1026, test.SumNumbers(Tree.Make([4, 9, 0, 5, 1])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.SumNumbers(Tree.Make([0])));
        Assert.Equal(7, test.SumNumbers(Tree.Make([7])));
        Assert.Equal(1, test.SumNumbers(Tree.Make([0, 1]))); // Starts with a 0
        Assert.Equal(1234, test.SumNumbers(Tree.Make([1, 2, null, 3, null, 4])));
    }
}
