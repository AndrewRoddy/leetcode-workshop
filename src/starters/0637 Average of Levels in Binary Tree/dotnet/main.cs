using System.Text.Json;

public class Solution
{
    public IList<double> AverageOfLevels(TreeNode? root)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().AverageOfLevels(Tree.Make([3, 9, 20, null, null, 15, 7]))));
    }
}
