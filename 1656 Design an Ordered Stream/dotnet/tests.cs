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

    // A different five letter word for every id
    private static string Word(int id)
    {
        return string.Concat($"{id:D5}".Select(digit => (char)(digit - '0' + 'a')));
    }

    [Fact]
    public void BiggestBackwards()
    {
        // 1000 values, the most LeetCode allows. Nothing comes out until the last one
        var stream = new OrderedStream(1000);
        for (int id = 1000; id > 1; id--) Assert.Equal(new string[] { }, stream.Insert(id, Word(id)));
        Assert.Equal(Enumerable.Range(1, 1000).Select(Word), stream.Insert(1, Word(1)));
    }

    [Fact]
    public void BiggestInOrder()
    {
        // Each value comes straight out
        var stream = new OrderedStream(1000);
        for (int id = 1; id <= 1000; id++) Assert.Equal(new string[] { Word(id) }, stream.Insert(id, Word(id)));
    }
}
