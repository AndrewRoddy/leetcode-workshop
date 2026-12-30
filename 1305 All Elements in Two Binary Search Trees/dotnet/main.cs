using System.Text.Json;

public class Solution
{
    public IList<int> GetAllElements(TreeNode? root1, TreeNode? root2)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().GetAllElements(Tree.Make([2, 1, 4]), Tree.Make([1, 0, 3]))));
    }
}
