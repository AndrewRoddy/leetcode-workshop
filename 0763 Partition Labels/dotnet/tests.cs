using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 9, 7, 8 }, test.PartitionLabels("ababcbacadefegdehijhklij"));
        Assert.Equal(new int[] { 10 }, test.PartitionLabels("eccbbbbdec"));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 1 }, test.PartitionLabels("a"));
        Assert.Equal(new int[] { 1, 1, 1 }, test.PartitionLabels("abc"));
        Assert.Equal(new int[] { 3 }, test.PartitionLabels("aaa"));
        Assert.Equal(new int[] { 1, 9 }, test.PartitionLabels("caedbdedda"));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 5 }, test.PartitionLabels("abcab")); // The c is inside
        Assert.Equal(new int[] { 2, 2, 2 }, test.PartitionLabels("aabbcc"));
        Assert.Equal(new int[] { 3, 3 }, test.PartitionLabels("abacdc"));
        Assert.Equal(new int[] { 13, 1, 1 }, test.PartitionLabels("qiejxqfnqceocmy"));
    }

    [Fact]
    public void Biggest()
    {
        var test = new Solution();
        // 500 letters, the most LeetCode allows
        string s = new string('a', 250) + new string('b', 250);
        Assert.Equal(new int[] { 250, 250 }, test.PartitionLabels(s));
    }

    [Fact]
    public void BiggestOnePart()
    {
        var test = new Solution();
        string s = string.Concat(Enumerable.Repeat("ab", 250));
        Assert.Equal(new int[] { 500 }, test.PartitionLabels(s));
    }
}
