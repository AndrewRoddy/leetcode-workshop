using System.Text.Json;

public class Solution
{
    public IList<int> DistanceK(TreeNode root, TreeNode target, int k)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        var root = Tree.Make([3, 5, 1, 6, 2, 0, 8, null, null, 7, 4])!;
        Console.WriteLine(JsonSerializer.Serialize(new Solution().DistanceK(root, root.left!, 2)));
    }
}
