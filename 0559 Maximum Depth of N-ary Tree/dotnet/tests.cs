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
}
