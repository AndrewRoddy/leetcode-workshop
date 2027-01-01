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

    [Fact]
    public void MoreEdges()
    {
        Assert.Equal(new int[] { 6, 7 }, Run([1, 2, 3, 4, 5, 6, 7], 2, 3)); // Up through the root and back down
        Assert.Equal(new int[] { 4, 5, 6, 7 }, Run([1, 2, 3, 4, 5, 6, 7], 1, 2));
        Assert.Equal(new int[] { }, Run([1, 2, 3], 2, 5));
    }

    [Fact]
    public void Biggest()
    {
        // 500 nodes in one long chain, the most LeetCode allows
        var valuesList = new List<int?> { 0 };
        for (int i = 1; i < 500; i++) valuesList.AddRange([null, i]);
        int?[] values = valuesList.ToArray();
        Assert.Equal(new int[] { 150, 350 }, Run(values, 250, 100));
    }

    [Fact]
    public void BiggestEndToEnd()
    {
        var valuesList = new List<int?> { 0 };
        for (int i = 1; i < 500; i++) valuesList.AddRange([null, i]);
        int?[] values = valuesList.ToArray();
        Assert.Equal(new int[] { 0 }, Run(values, 499, 499));
    }
}
