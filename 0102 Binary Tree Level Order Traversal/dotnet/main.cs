using System.Text.Json;

public class Solution
{
    public IList<IList<int>> LevelOrder(TreeNode? root)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().LevelOrder(Tree.Make([3, 9, 20, null, null, 15, 7]))));
    }
}
