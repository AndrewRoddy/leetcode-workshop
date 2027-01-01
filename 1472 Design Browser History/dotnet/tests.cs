using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var history = new BrowserHistory("leetcode.com");
        history.Visit("google.com");
        history.Visit("facebook.com");
        history.Visit("youtube.com");
        Assert.Equal("facebook.com", history.Back(1));
        Assert.Equal("google.com", history.Back(1));
        Assert.Equal("facebook.com", history.Forward(1));
        history.Visit("linkedin.com");
        Assert.Equal("linkedin.com", history.Forward(2));
        Assert.Equal("google.com", history.Back(2));
        Assert.Equal("leetcode.com", history.Back(7));
    }

    [Fact]
    public void NeverLeavesHome()
    {
        var history = new BrowserHistory("a.com");
        Assert.Equal("a.com", history.Back(5));
        Assert.Equal("a.com", history.Forward(5));
    }

    [Fact]
    public void VisitAfterGoingBack()
    {
        var history = new BrowserHistory("a.com");
        history.Visit("b.com");
        history.Visit("c.com");
        Assert.Equal("a.com", history.Back(2));
        history.Visit("d.com");
        Assert.Equal("d.com", history.Forward(1));
        Assert.Equal("a.com", history.Back(1));
        Assert.Equal("d.com", history.Forward(9)); // b.com and c.com are gone
    }

    // A different address for every number
    private static string Site(int i)
    {
        return $"{(char)('a' + i / 26)}{(char)('a' + i % 26)}.com";
    }

    [Fact]
    public void ManyPages()
    {
        // 100 pages after the first, like aa.com and ab.com
        var history = new BrowserHistory("home.com");
        for (int i = 0; i < 100; i++) history.Visit(Site(i));
        Assert.Equal(Site(98), history.Back(1));
        Assert.Equal("home.com", history.Back(99));
        Assert.Equal(Site(49), history.Forward(50));
        history.Visit("new.com");
        Assert.Equal("new.com", history.Forward(100));
        Assert.Equal(Site(49), history.Back(1));
        Assert.Equal("home.com", history.Back(100));
    }
}
