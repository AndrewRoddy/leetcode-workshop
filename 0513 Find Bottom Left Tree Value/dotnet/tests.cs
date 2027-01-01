using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(1, test.FindBottomLeftValue(Tree.Make([2, 1, 3])));
        Assert.Equal(7, test.FindBottomLeftValue(Tree.Make([1, 2, 3, 4, null, 5, 6, null, null, 7])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(-1, test.FindBottomLeftValue(Tree.Make([-1])));
        Assert.Equal(2, test.FindBottomLeftValue(Tree.Make([1, null, 2]))); // Only a right side
        Assert.Equal(4, test.FindBottomLeftValue(Tree.Make([1, 2, 3, null, 4, 5])));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(6, test.FindBottomLeftValue(Tree.Make([1, 2, 3, 4, null, null, 5, null, null, 6]))); // The deepest is on the right side
        Assert.Equal(3, test.FindBottomLeftValue(Tree.Make([5, 4, 6, 3, null, null, 7])));
        Assert.Equal(-1, test.FindBottomLeftValue(Tree.Make([0, null, -1])));
    }

    [Fact]
    public void Big()
    {
        var test = new Solution();
        // A full tree with 13 levels
        int?[] values = Enumerable.Range(0, 8191).Select(i => (int?)i).ToArray();
        Assert.Equal(4095, test.FindBottomLeftValue(Tree.Make(values)));
    }

    [Fact]
    public void LongChain()
    {
        var test = new Solution();
        var valuesList = new List<int?> { 0 };
        for (int i = 1; i < 1000; i++) valuesList.AddRange([null, i]);
        int?[] values = valuesList.ToArray();
        Assert.Equal(999, test.FindBottomLeftValue(Tree.Make(values)));
    }
}
