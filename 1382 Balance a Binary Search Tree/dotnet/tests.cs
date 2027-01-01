using Xunit;

public class Tests
{
    private static List<int> Inorder(TreeNode? root)
    {
        return root == null ? [] : [.. Inorder(root.left), root.val, .. Inorder(root.right)];
    }

    // Returns the height, or -1 if any node is unbalanced
    private static int Height(TreeNode? root)
    {
        if (root == null) return 0;
        int left = Height(root.left), right = Height(root.right);
        if (left < 0 || right < 0 || Math.Abs(left - right) > 1) return -1;
        return 1 + Math.Max(left, right);
    }

    // Any balanced tree works, as long as it has the right values in order
    private static bool IsValid(TreeNode? root, int[] expected)
    {
        return Inorder(root).SequenceEqual(expected) && Height(root) >= 0;
    }

    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.True(IsValid(test.BalanceBST(Tree.Make([1, null, 2, null, 3, null, 4])), [1, 2, 3, 4]));
        Assert.True(IsValid(test.BalanceBST(Tree.Make([2, 1, 3])), [1, 2, 3]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.True(IsValid(test.BalanceBST(Tree.Make([1])), [1]));
        Assert.True(IsValid(test.BalanceBST(Tree.Make([5, 4, null, 3, null, 2, null, 1])), [1, 2, 3, 4, 5]));
        Assert.True(IsValid(test.BalanceBST(Tree.Make([1, null, 7, 2, null, null, 6, 3, null, null, 5, 4])), [1, 2, 3, 4, 5, 6, 7])); // Zigzags down
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.True(IsValid(test.BalanceBST(Tree.Make([4, 3, null, 2, null, 1])), [1, 2, 3, 4]));
    }

    [Fact]
    public void LongChain()
    {
        var test = new Solution();
        var valuesList = new List<int?> { 1 };
        for (int i = 1; i < 1000; i++) valuesList.AddRange([null, i + 1]);
        int?[] values = valuesList.ToArray();
        int[] expected = Enumerable.Range(0, 1000).Select(i => i + 1).ToArray();
        Assert.True(IsValid(test.BalanceBST(Tree.Make(values)), expected));
    }

    [Fact]
    public void LongChainLeft()
    {
        var test = new Solution();
        var valuesList = new List<int?> { 1000 };
        for (int i = 1; i < 1000; i++) valuesList.AddRange([1000 - i, null]);
        int?[] values = valuesList.ToArray();
        int[] expected = Enumerable.Range(0, 1000).Select(i => i + 1).ToArray();
        Assert.True(IsValid(test.BalanceBST(Tree.Make(values)), expected));
    }
}
