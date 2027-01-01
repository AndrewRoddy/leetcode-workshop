using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var test = new Solution();
        Assert.Equal(2, test.NumUniqueEmails(["test.email+alex@leetcode.com", "test.e.mail+bob.cathy@leetcode.com", "testemail+david@lee.tcode.com"]));
        Assert.Equal(3, test.NumUniqueEmails(["a@leetcode.com", "b@leetcode.com", "c@leetcode.com"]));
    }

    [Fact]
    public void Edges()
    {
        var test = new Solution();
        Assert.Equal(1, test.NumUniqueEmails(["a@x.com"]));
        Assert.Equal(1, test.NumUniqueEmails(["a.b@x.com", "ab@x.com", "a.b+c@x.com"]));
        Assert.Equal(2, test.NumUniqueEmails(["ab@x.y.com", "ab@xy.com"])); // Dots matter in the domain
        Assert.Equal(1, test.NumUniqueEmails(["a+b+c@x.com", "a+d@x.com"]));
    }

    [Fact]
    public void MoreEdges()
    {
        var test = new Solution();
        Assert.Equal(1, test.NumUniqueEmails(["a.b.c@x.com", "abc@x.com"])); // More than one dot
        Assert.Equal(2, test.NumUniqueEmails(["ab@c.com", "a@bc.com"])); // The @ is in a different place
        Assert.Equal(1, test.NumUniqueEmails(["a+b.c@x.com", "a+@x.com", "a@x.com"]));
    }
}
