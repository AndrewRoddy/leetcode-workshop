using System.Text.Json;

public class Solution
{
    public IList<int> LargestValues(TreeNode? root)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().LargestValues(Tree.Make([1, 3, 2, 5, 3, null, 9]))));
    }
}
