using System.Text.Json;

public class Solution
{
    public ListNode? SwapPairs(ListNode? head)
    {
        // code here
        return null;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(Linked.Values(new Solution().SwapPairs(Linked.Make([1, 2, 3, 4])))));
    }
}
