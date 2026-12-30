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
}
