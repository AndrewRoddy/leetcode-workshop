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

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(10, test.SumNumbers(Tree.Make([1, 0])));
        Assert.Equal(20, test.SumNumbers(Tree.Make([1, 0, 0])));
        Assert.Equal(159, test.SumNumbers(Tree.Make([1, null, 5, 9])));
        Assert.Equal(0, test.SumNumbers(Tree.Make([0, 0, 0])));
    }

    [Fact]
    public void LongChain()
    {
        var test = new Solution();
        var valuesList = new List<int?> { 1 };
        for (int i = 1; i < 9; i++) valuesList.AddRange([null, i + 1]);
        int?[] values = valuesList.ToArray();
        Assert.Equal(123456789, test.SumNumbers(Tree.Make(values)));
    }

    [Fact]
    public void FullTree()
    {
        var test = new Solution();
        // 32 leaves, and each one makes 111111
        int?[] values = Enumerable.Range(0, 63).Select(i => (int?)(1)).ToArray();
        Assert.Equal(3555552, test.SumNumbers(Tree.Make(values)));
    }
}
