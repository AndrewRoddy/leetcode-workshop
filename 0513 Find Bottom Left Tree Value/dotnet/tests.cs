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
}
