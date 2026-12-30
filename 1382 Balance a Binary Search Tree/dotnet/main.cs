using System.Text.Json;

public class Solution
{
    public TreeNode? BalanceBST(TreeNode? root)
    {
        // code here
        return null;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(Tree.Values(new Solution().BalanceBST(Tree.Make([1, null, 2, null, 3, null, 4])))));
    }
}
