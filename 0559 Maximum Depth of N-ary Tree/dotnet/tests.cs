using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        var three = new Node(3, [new Node(5), new Node(6)]);
        Assert.Equal(3, test.MaxDepth(new Node(1, [three, new Node(2), new Node(4)])));
        Assert.Equal(1, test.MaxDepth(new Node(1)));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(0, test.MaxDepth(null));
        Assert.Equal(2, test.MaxDepth(new Node(1, [new Node(2), new Node(3), new Node(4)])));
    }

    [Fact]
    public void LongChain()
    {
        var chain = new Node(1);
        for (int i = 2; i <= 1000; i++) chain = new Node(i, [chain]);
        Assert.Equal(1000, new Solution().MaxDepth(chain));
    }

    [Fact]
    public void DeepestOnTheRight()
    {
        var test = new Solution();
        // The deepest one isn't under the first child
        var four = new Node(4, [new Node(5, [new Node(6)])]);
        Assert.Equal(4, test.MaxDepth(new Node(1, [new Node(2), new Node(3), four])));
    }

    [Fact]
    public void Widest()
    {
        var test = new Solution();
        // 10,000 nodes, the most LeetCode allows. All but the first are on one level
        var children = Enumerable.Range(0, 9999).Select(i => new Node(i)).ToArray();
        Assert.Equal(2, test.MaxDepth(new Node(1, [.. children])));
    }
}
