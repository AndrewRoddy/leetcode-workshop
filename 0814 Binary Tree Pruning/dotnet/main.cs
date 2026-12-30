using System.Text.Json;

public class Solution
{
    public TreeNode? PruneTree(TreeNode? root)
    {
        // code here
        return null;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(Tree.Values(new Solution().PruneTree(Tree.Make([1, null, 0, 0, 1])))));
    }
}
