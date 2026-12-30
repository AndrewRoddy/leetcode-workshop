using System.Text.Json;

public class Solution
{
    public IList<string> PrintVertically(string s)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().PrintVertically("HOW ARE YOU")));
    }
}
