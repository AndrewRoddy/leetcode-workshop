using System.Text.Json;

public class Solution
{
    public TreeNode? RemoveLeafNodes(TreeNode? root, int target)
    {
        // code here
        return null;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(Tree.Values(new Solution().RemoveLeafNodes(Tree.Make([1, 2, 3, 2, null, 2, 4]), 2))));
    }
}
