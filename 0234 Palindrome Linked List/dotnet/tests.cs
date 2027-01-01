using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(test.IsPalindrome(Linked.Make([1, 2, 2, 1])));
        Assert.False(test.IsPalindrome(Linked.Make([1, 2])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.True(test.IsPalindrome(Linked.Make([1])));
        Assert.True(test.IsPalindrome(Linked.Make([1, 2, 1])));
        Assert.False(test.IsPalindrome(Linked.Make([1, 2, 3, 1])));
        Assert.False(test.IsPalindrome(Linked.Make([1, 1, 2, 1])));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.False(test.IsPalindrome(Linked.Make([1, 2, 1, 2]))); // The halves match, but not backwards
        Assert.False(test.IsPalindrome(Linked.Make([1, 0, 0])));
        Assert.False(test.IsPalindrome(Linked.Make([1, 0, 2])));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 100,000 nodes, the most LeetCode allows
        int[] values = Enumerable.Range(0, 100000).Select(i => i < 50000 ? i % 10 : (99999 - i) % 10).ToArray();
        Assert.True(test.IsPalindrome(Linked.Make(values)));
    }

    [Fact]
    public void OneDifferent()
    {
        var test = new Solution();
        // Only the last node is different
        int[] values = Enumerable.Range(0, 100000).Select(i => i == 99999 ? 1 : 0).ToArray();
        Assert.False(test.IsPalindrome(Linked.Make(values)));
    }
}
