using System.Text.Json;

public class Solution
{
    public IList<IList<int>> CombinationSum(int[] candidates, int target)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().CombinationSum([2, 3, 6, 7], 7)));
    }
}
