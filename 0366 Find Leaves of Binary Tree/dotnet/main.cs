using System.Text.Json;

public class Solution
{
    public IList<IList<int>> FindLeaves(TreeNode? root)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().FindLeaves(Tree.Make([1, 2, 3, 4, 5]))));
    }
}
