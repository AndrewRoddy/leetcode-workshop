using Xunit;

public class Tests
{
    // Builds a graph from LeetCode's format, and returns every node in order
    private static Node[] MakeGraph(int[][] neighbors)
    {
        var nodes = neighbors.Select((_, i) => new Node(i + 1)).ToArray();
        for (int i = 0; i < nodes.Length; i++)
        {
            foreach (int neighbor in neighbors[i]) nodes[i].neighbors.Add(nodes[neighbor - 1]);
        }
        return nodes;
    }

    // The copy has to be connected the same way, without using any of the original nodes
    private static void Check(int[][] neighbors)
    {
        var nodes = MakeGraph(neighbors);
        var copy = new Solution().CloneGraph(nodes.FirstOrDefault());
        if (nodes.Length == 0)
        {
            Assert.Null(copy);
            return;
        }

        Assert.NotNull(copy);
        Assert.Equal(1, copy.val);
        var found = new Dictionary<int, Node> { [1] = copy };
        var toCheck = new Queue<Node>([copy]);
        while (toCheck.TryDequeue(out var node))
        {
            Assert.False(nodes.Contains(node), "Used an original node");
            Assert.Equal(neighbors[node.val - 1], node.neighbors.Select(neighbor => neighbor.val));
            foreach (var neighbor in node.neighbors)
            {
                if (found.TryAdd(neighbor.val, neighbor)) toCheck.Enqueue(neighbor);
                Assert.True(found[neighbor.val] == neighbor, "Copied the same node twice");
            }
        }
        Assert.Equal(nodes.Length, found.Count);
    }

    [Fact]
    public void Examples()
    {
        Check([[2, 4], [1, 3], [2, 4], [1, 3]]);
        Check([[]]); // One node with no neighbors
        Check([]); // No nodes
    }

    [Fact]
    public void Edges()
    {
        Check([[2], [1]]);
        Check([[2, 3], [1, 3], [1, 2]]);
        Check([[2], [1, 3], [2, 4], [3]]); // A line
    }

    [Fact]
    public void MoreEdges()
    {
        Check([[2, 3, 4], [1], [1], [1]]); // All connected to the first one
    }

    [Fact]
    public void Biggest()
    {
        // 100 nodes in one big circle, the most LeetCode allows
        int[][] node = Enumerable.Range(0, 100).Select(i => new int[] { (i + 99) % 100 + 1, (i + 1) % 100 + 1 }).ToArray();
        Check(node);
    }
}
