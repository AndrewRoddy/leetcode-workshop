using System.Text.Json;

public class Solution
{
    public IList<string> LetterCasePermutation(string s)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().LetterCasePermutation("a1b2")));
    }
}
