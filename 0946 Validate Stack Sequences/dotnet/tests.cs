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
}
