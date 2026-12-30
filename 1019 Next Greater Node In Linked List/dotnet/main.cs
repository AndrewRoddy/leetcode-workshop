using System.Text.Json;

public class Solution
{
    public int[] NextLargerNodes(ListNode? head)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().NextLargerNodes(Linked.Make([2, 1, 5]))));
    }
}
