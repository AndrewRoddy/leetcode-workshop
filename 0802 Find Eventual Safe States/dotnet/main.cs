using System.Text.Json;

public class Solution
{
    public IList<int> EventualSafeNodes(int[][] graph)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().EventualSafeNodes([[1, 2], [2, 3], [5], [0], [5], [], []])));
    }
}
