using System.Text.Json;

public class Solution
{
    public int[] FindRedundantConnection(int[][] edges)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().FindRedundantConnection([[1, 2], [1, 3], [2, 3]])));
    }
}
