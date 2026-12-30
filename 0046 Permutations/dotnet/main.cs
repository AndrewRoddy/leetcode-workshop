using System.Text.Json;

public class Solution
{
    public IList<IList<int>> Permute(int[] nums)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().Permute([1, 2, 3])));
    }
}
