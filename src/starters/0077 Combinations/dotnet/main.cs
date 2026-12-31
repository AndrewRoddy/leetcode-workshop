using System.Text.Json;

public class Solution
{
    public IList<IList<int>> Combine(int n, int k)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().Combine(4, 2)));
    }
}
