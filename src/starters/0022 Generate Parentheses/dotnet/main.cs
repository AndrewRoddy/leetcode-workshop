using System.Text.Json;

public class Solution
{
    public IList<string> GenerateParenthesis(int n)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().GenerateParenthesis(3)));
    }
}
