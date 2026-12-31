using System.Text.Json;

public class Solution
{
    public TreeNode? ConvertBST(TreeNode? root)
    {
        // code here
        return null;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(Tree.Values(new Solution().ConvertBST(Tree.Make([4, 1, 6, 0, 2, 5, 7, null, null, null, 3, null, null, null, 8])))));
    }
}
