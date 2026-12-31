using System.Text.Json;

public class Solution
{
    public ListNode?[] SplitListToParts(ListNode? head, int k)
    {
        // code here
        return [];
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(new Solution().SplitListToParts(Linked.Make([1, 2, 3]), 5).Select(Linked.Values)));
    }
}
