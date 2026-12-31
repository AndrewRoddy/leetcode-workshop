using System.Text.Json;

public class Solution
{
    public int[] Intersect(int[] nums1, int[] nums2)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().Intersect([1, 2, 2, 1], [2, 2])));
    }
}
