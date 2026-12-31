using System.Text.Json;

public class Solution
{
    public ListNode? MergeTwoLists(ListNode? list1, ListNode? list2)
    {
        // code here
        return null;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine(JsonSerializer.Serialize(Linked.Values(new Solution().MergeTwoLists(Linked.Make([1, 2, 4]), Linked.Make([1, 3, 4])))));
    }
}
