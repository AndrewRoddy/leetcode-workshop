public class BrowserHistory
{
    public BrowserHistory(string homepage)
    {
        // code here
    }

    public void Visit(string url)
    {
        // code here
    }

    public string Back(int steps)
    {
        // code here
        return "";
    }

    public string Forward(int steps)
    {
        // code here
        return "";
    }
}

public class Program
{
    public static void Main()
    {
        var history = new BrowserHistory("leetcode.com");
        history.Visit("google.com");
        history.Visit("facebook.com");
        history.Visit("youtube.com");
        Console.WriteLine(history.Back(1));
        Console.WriteLine(history.Back(1));
        Console.WriteLine(history.Forward(1));
        history.Visit("linkedin.com");
        Console.WriteLine(history.Forward(2));
        Console.WriteLine(history.Back(2));
        Console.WriteLine(history.Back(7));
    }
}
