using System.Text.Json;

public class Solution
{
    public IList<IList<int>> AllPathsSourceTarget(int[][] graph)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().AllPathsSourceTarget([[1, 2], [3], [3], []])));
    }
}
