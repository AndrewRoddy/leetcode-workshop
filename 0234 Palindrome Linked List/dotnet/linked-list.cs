// LeetCode's linked list node
public class ListNode
{
    public int val;
    public ListNode? next;
    public ListNode(int val = 0, ListNode? next = null)
    {
        this.val = val;
        this.next = next;
    }
}

public static class Linked
{
    public static ListNode? Make(int[] values)
    {
        ListNode? head = null;
        for (int i = values.Length - 1; i >= 0; i--) head = new ListNode(values[i], head);
        return head;
    }

    public static int[] Values(ListNode? head)
    {
        var values = new List<int>();
        for (; head != null; head = head.next) values.Add(head.val);
        return values.ToArray();
    }
}
