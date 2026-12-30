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
}
