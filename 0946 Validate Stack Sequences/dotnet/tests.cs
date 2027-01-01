using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(test.ValidateStackSequences([1, 2, 3, 4, 5], [4, 5, 3, 2, 1]));
        Assert.False(test.ValidateStackSequences([1, 2, 3, 4, 5], [4, 3, 5, 1, 2]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.True(test.ValidateStackSequences([0], [0]));
        Assert.True(test.ValidateStackSequences([1, 2, 3], [1, 2, 3])); // Pop right after each push
        Assert.False(test.ValidateStackSequences([1, 2, 3], [3, 1, 2]));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.True(test.ValidateStackSequences([1, 2], [2, 1]));
        Assert.True(test.ValidateStackSequences([1, 2, 3, 4], [2, 4, 3, 1]));
        Assert.False(test.ValidateStackSequences([1, 2, 3, 4], [4, 1, 2, 3]));
        Assert.True(test.ValidateStackSequences([2, 1, 0], [1, 2, 0]));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 1000 numbers, the most LeetCode allows, popped in the opposite order
        int[] pushed = Enumerable.Range(0, 1000).ToArray();
        int[] popped = Enumerable.Range(0, 1000).Select(i => 999 - i).ToArray();
        Assert.True(test.ValidateStackSequences(pushed, popped));
    }

    [Fact]
    public void BiggestWrongOrder()
    {
        var test = new Solution();
        // After popping the 999, the 998 has to come before the 0
        int[] pushed = Enumerable.Range(0, 1000).ToArray();
        int[] popped = Enumerable.Range(0, 1000).Select(i => i == 0 ? 999 : i - 1).ToArray();
        Assert.False(test.ValidateStackSequences(pushed, popped));
    }
}
