using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var stream = new OrderedStream(5);
        Assert.Equal(new string[] { }, stream.Insert(3, "ccccc"));
        Assert.Equal(new string[] { "aaaaa" }, stream.Insert(1, "aaaaa"));
        Assert.Equal(new string[] { "bbbbb", "ccccc" }, stream.Insert(2, "bbbbb"));
        Assert.Equal(new string[] { }, stream.Insert(5, "eeeee"));
        Assert.Equal(new string[] { "ddddd", "eeeee" }, stream.Insert(4, "ddddd"));
    }

    [Fact]
    public void OneValue()
    {
        var stream = new OrderedStream(1);
        Assert.Equal(new string[] { "hello" }, stream.Insert(1, "hello"));
    }

    [Fact]
    public void Backwards()
    {
        var stream = new OrderedStream(3);
        Assert.Equal(new string[] { }, stream.Insert(3, "ccccc"));
        Assert.Equal(new string[] { }, stream.Insert(2, "bbbbb"));
        Assert.Equal(new string[] { "aaaaa", "bbbbb", "ccccc" }, stream.Insert(1, "aaaaa"));
    }
}
