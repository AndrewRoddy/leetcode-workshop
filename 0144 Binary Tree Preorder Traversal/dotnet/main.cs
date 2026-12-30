using System.Text.Json;

public class Solution
{
    public IList<int> PreorderTraversal(TreeNode? root)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().PreorderTraversal(Tree.Make([1, null, 2, 3]))));
    }
}
