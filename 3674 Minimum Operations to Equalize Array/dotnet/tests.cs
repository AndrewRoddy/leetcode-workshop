using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(1, test.MinOperations([1, 2]));
        Assert.Equal(0, test.MinOperations([5, 5, 5]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.MinOperations([7]));
        Assert.Equal(1, test.MinOperations([1, 2, 1])); // First and last match, middle doesn't
        Assert.Equal(1, test.MinOperations([4, 4, 4, 5]));
        Assert.Equal(1, test.MinOperations([1, 2, 3])); // One operation is enough, however many are different
        Assert.Equal(1, test.MinOperations([1, 2, 2]));
    }

    [Fact]
    public void Biggest()
    {
        // 100 numbers, the most LeetCode allows
        var test = new Solution();
        Assert.Equal(1, test.MinOperations(Enumerable.Range(1, 100).ToArray()));
        Assert.Equal(0, test.MinOperations(Enumerable.Repeat(100000, 100).ToArray()));
    }
}
