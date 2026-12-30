// LeetCode's tree node
public class TreeNode
{
    public int val;
    public TreeNode? left;
    public TreeNode? right;
    public TreeNode(int val = 0, TreeNode? left = null, TreeNode? right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}

public static class Tree
{
    // Builds a tree from LeetCode's format, like [4, 2, 7, null, 3]
    public static TreeNode? Make(int?[] values)
    {
        var nodes = values.Select(value => value is int val ? new TreeNode(val) : null).ToArray();
        int next = 1;
        foreach (var node in nodes)
        {
            if (node == null) continue;
            if (next < nodes.Length) node.left = nodes[next++];
            if (next < nodes.Length) node.right = nodes[next++];
        }
        return nodes.FirstOrDefault();
    }

    // Turns a tree back into LeetCode's format
    public static int?[] Values(TreeNode? root)
    {
        var values = new List<int?>();
        var nodes = new Queue<TreeNode?>([root]);
        while (nodes.TryDequeue(out var node))
        {
            values.Add(node?.val);
            if (node == null) continue;
            nodes.Enqueue(node.left);
            nodes.Enqueue(node.right);
        }
        return values.Take(values.FindLastIndex(value => value != null) + 1).ToArray();
    }
}
