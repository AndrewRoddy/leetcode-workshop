using Xunit;

public class Tests
{
    private static List<int> Inorder(TreeNode? root)
    {
        return root == null ? [] : [.. Inorder(root.left), root.val, .. Inorder(root.right)];
    }

    // Any tree works, as long as it has the right values in order
    private static bool IsValid(TreeNode? root, int[] expected)
    {
        return Inorder(root).SequenceEqual(expected);
    }

    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(IsValid(test.InsertIntoBST(Tree.Make([4, 2, 7, 1, 3]), 5), [1, 2, 3, 4, 5, 7]));
        Assert.True(IsValid(test.InsertIntoBST(Tree.Make([40, 20, 60, 10, 30, 50, 70]), 25), [10, 20, 25, 30, 40, 50, 60, 70]));
        Assert.True(IsValid(test.InsertIntoBST(Tree.Make([]), 5), [5]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.True(IsValid(test.InsertIntoBST(Tree.Make([1]), 2), [1, 2]));
        Assert.True(IsValid(test.InsertIntoBST(Tree.Make([5, 3, 8]), -4), [-4, 3, 5, 8])); // New smallest
        Assert.True(IsValid(test.InsertIntoBST(Tree.Make([5, 3, 8]), 100), [3, 5, 8, 100])); // New largest
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.True(IsValid(test.InsertIntoBST(Tree.Make([5, 3, 8, 2, 4, 7, 9]), 6), [2, 3, 4, 5, 6, 7, 8, 9]));
        Assert.True(IsValid(test.InsertIntoBST(Tree.Make([100, 50]), 75), [50, 75, 100]));
    }

    [Fact]
    public void LongChain()
    {
        var test = new Solution();
        // Every even number, so 999 goes in the middle
        var valuesList = new List<int?> { 0 };
        for (int i = 1; i < 1000; i++) valuesList.AddRange([null, i * 2]);
        int?[] values = valuesList.ToArray();
        int[] expected = Enumerable.Range(0, 1001).Select(i => i < 500 ? i * 2 : i == 500 ? 999 : i * 2 - 2).ToArray();
        Assert.True(IsValid(test.InsertIntoBST(Tree.Make(values), 999), expected));
    }
}
