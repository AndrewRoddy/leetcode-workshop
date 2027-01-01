using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(new string[] { "HAY", "ORO", "WEU" }, test.PrintVertically("HOW ARE YOU"));
        Assert.Equal(new string[] { "TBONTB", "OEROOE", "   T" }, test.PrintVertically("TO BE OR NOT TO BE"));
        Assert.Equal(new string[] { "CIC", "OSO", "N M", "T I", "E N", "S G", "T" }, test.PrintVertically("CONTEST IS COMING"));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(new string[] { "A" }, test.PrintVertically("A"));
        Assert.Equal(new string[] { "H", "E", "L", "L", "O" }, test.PrintVertically("HELLO"));
        Assert.Equal(new string[] { "ABD", " CE", "  F" }, test.PrintVertically("A BC DEF"));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(new string[] { "ACD", "B E", "  F" }, test.PrintVertically("AB C DEF"));
        Assert.Equal(new string[] { "AD", "B", "C" }, test.PrintVertically("ABC D")); // No spaces at the end
        Assert.Equal(new string[] { "ABC" }, test.PrintVertically("A B C"));
    }
}
