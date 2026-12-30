// LeetCode's n-ary tree node
public class Node
{
    public int val;
    public IList<Node> children;
    public Node(int val = 0, IList<Node>? children = null)
    {
        this.val = val;
        this.children = children ?? [];
    }
}

public class Solution
{
    public int MaxDepth(Node? root)
    {
        // code here
        return 0;
    }
}

public class Program
{
    public static void Main()
    {
        var three = new Node(3, [new Node(5), new Node(6)]);
        Console.WriteLine(new Solution().MaxDepth(new Node(1, [three, new Node(2), new Node(4)])));
    }
}
