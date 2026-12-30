using Xunit;

public class Tests
{
    private static TreeNode? FindNode(TreeNode? root, int value)
    {
        if (root == null || root.val == value) return root;
        return FindNode(root.left, value) ?? FindNode(root.right, value);
    }

    // target has to be a node from the tree, so this finds it by value
    // The answer can be in any order, so it is sorted too
    private static IEnumerable<int> Run(int?[] values, int target, int k)
    {
        var root = Tree.Make(values)!;
        return new Solution().DistanceK(root, FindNode(root, target)!, k).Order();
    }

    [Fact]
    public void Examples()
    {
        Assert.Equal(new int[] { 1, 4, 7 }, Run([3, 5, 1, 6, 2, 0, 8, null, null, 7, 4], 5, 2));
        Assert.Equal(new int[] { }, Run([1], 1, 3));
    }

    [Fact]
    public void Edges()
    {
        Assert.Equal(new int[] { 5 }, Run([3, 5, 1, 6, 2, 0, 8, null, null, 7, 4], 5, 0)); // Zero steps away is the node itself
        Assert.Equal(new int[] { 3, 6 }, Run([3, 5, 1, 6, 2, 0, 8, null, null, 7, 4], 7, 3));
        Assert.Equal(new int[] { 1 }, Run([0, 1, null, 3, 2], 2, 1));
        Assert.Equal(new int[] { 3 }, Run([1, 2, null, 3], 1, 2));
    }
}
