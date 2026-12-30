using System.Text.Json;

public class Solution
{
    public IList<int> InorderTraversal(TreeNode? root)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().InorderTraversal(Tree.Make([1, null, 2, 3]))));
    }
}
