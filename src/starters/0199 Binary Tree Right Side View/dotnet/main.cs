using System.Text.Json;

public class Solution
{
    public IList<int> RightSideView(TreeNode? root)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().RightSideView(Tree.Make([1, 2, 3, null, 5, null, 4]))));
    }
}
