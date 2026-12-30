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
}
