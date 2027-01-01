using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 1, 3, 2 }, test.InorderTraversal(Tree.Make([1, null, 2, 3])));
        Assert.Equal(new int[] { 4, 2, 6, 5, 7, 1, 3, 9, 8 }, test.InorderTraversal(Tree.Make([1, 2, 3, 4, 5, null, 8, null, null, 6, 7, 9])));
        Assert.Equal(new int[] { }, test.InorderTraversal(Tree.Make([])));
        Assert.Equal(new int[] { 1 }, test.InorderTraversal(Tree.Make([1])));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new int[] { 1, 2, 3, 4, 5, 6, 7 }, test.InorderTraversal(Tree.Make([4, 2, 6, 1, 3, 5, 7]))); // A search tree comes out sorted
        Assert.Equal(new int[] { 1, 2, 3 }, test.InorderTraversal(Tree.Make([3, 2, null, 1])));
        Assert.Equal(new int[] { 1, 1, 1 }, test.InorderTraversal(Tree.Make([1, 1, 1])));
    }

    [Fact]
    public void Biggest()
    {
        // 100 nodes in one long chain, the most LeetCode allows
        var test = new Solution();
        var left = new List<int?> { 100 };
        var right = new List<int?> { 1 };
        for (int i = 1; i < 100; i++)
        {
            left.AddRange([100 - i, null]);
            right.AddRange([null, i + 1]);
        }
        Assert.Equal(Enumerable.Range(1, 100), test.InorderTraversal(Tree.Make(left.ToArray())));
        Assert.Equal(Enumerable.Range(1, 100), test.InorderTraversal(Tree.Make(right.ToArray())));
    }
}
