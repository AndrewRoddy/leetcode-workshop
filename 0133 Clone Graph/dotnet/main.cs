// LeetCode's graph node
public class Node
{
    public int val;
    public IList<Node> neighbors;
    public Node(int val = 0, IList<Node>? neighbors = null)
    {
        this.val = val;
        this.neighbors = neighbors ?? new List<Node>();
    }
}

public class Solution
{
    public Node? CloneGraph(Node? node)
    {
        // code here
        return null;
    }
}

public class Program
{
    public static void Main()
    {
        var one = new Node(1);
        var two = new Node(2, [one]);
        one.neighbors.Add(two);

        var copy = new Solution().CloneGraph(one);
        Console.WriteLine(copy == null ? "null" : $"{copy.val} is next to {copy.neighbors[0].val}");
    }
}
