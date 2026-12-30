using System.Text.Json;

public class Solution
{
    public void MoveZeroes(int[] nums)
    {
        // code here
    }
}

public class Program
{
    public static void Main()
    {
        int[] nums = [0, 1, 0, 3, 12];
        new Solution().MoveZeroes(nums);
        Console.WriteLine(JsonSerializer.Serialize(nums));
    }
}
