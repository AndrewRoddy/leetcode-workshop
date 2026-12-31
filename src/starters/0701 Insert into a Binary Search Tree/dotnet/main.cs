using System.Text.Json;

public class Solution
{
    public TreeNode? InsertIntoBST(TreeNode? root, int val)
    {
        // code here
        return null;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(Tree.Values(new Solution().InsertIntoBST(Tree.Make([4, 2, 7, 1, 3]), 5))));
    }
}
