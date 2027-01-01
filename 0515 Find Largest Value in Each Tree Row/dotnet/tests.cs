using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 1, 3, 9 }, test.LargestValues(Tree.Make([1, 3, 2, 5, 3, null, 9])));
        Assert.Equal(new int[] { 1, 3 }, test.LargestValues(Tree.Make([1, 2, 3])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { }, test.LargestValues(Tree.Make([])));
        Assert.Equal(new int[] { -5 }, test.LargestValues(Tree.Make([-5])));
        Assert.Equal(new int[] { 0, -1 }, test.LargestValues(Tree.Make([0, -3, -1]))); // A row of negatives
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { -2147483648 }, test.LargestValues(Tree.Make([-2147483648]))); // The smallest number allowed
        Assert.Equal(new int[] { 5, 6, 9 }, test.LargestValues(Tree.Make([5, 4, 6, 9, null, null, 1])));
        Assert.Equal(new int[] { 1, -8, -6 }, test.LargestValues(Tree.Make([1, -9, -8, -7, -6])));
    }

    [Fact]
    public void Big()
    {
        var test = new Solution();
        // A full tree with 13 levels
        int?[] values = Enumerable.Range(0, 8191).Select(i => (int?)i).ToArray();
        Assert.Equal(new int[] { 0, 2, 6, 14, 30, 62, 126, 254, 510, 1022, 2046, 4094, 8190 }, test.LargestValues(Tree.Make(values)));
    }

    [Fact]
    public void LongChain()
    {
        var test = new Solution();
        var valuesList = new List<int?> { 0 };
        for (int i = 1; i < 1000; i++) valuesList.AddRange([null, 0 - i]);
        int?[] values = valuesList.ToArray();
        int[] expected = Enumerable.Range(0, 1000).Select(i => 0 - i).ToArray();
        Assert.Equal(expected, test.LargestValues(Tree.Make(values)));
    }
}
