using System.Text.Json;

public class Solution
{
    public ListNode? SortList(ListNode? head)
    {
        // code here
        return null;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(Linked.Values(new Solution().SortList(Linked.Make([4, 2, 1, 3])))));
    }
}
