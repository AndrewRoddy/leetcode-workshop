public class Trie
{
    public Trie()
    {
        // code here
    }

    public void Insert(string word)
    {
        // code here
    }

    public bool Search(string word)
    {
        // code here
        return false;
    }

    public bool StartsWith(string prefix)
    {
        // code here
        return false;
    }
}

public class Program
{
    public static void Main()
    {
        var trie = new Trie();
        trie.Insert("apple");
        Console.WriteLine(trie.Search("apple"));
        Console.WriteLine(trie.Search("app"));
        Console.WriteLine(trie.StartsWith("app"));
        trie.Insert("app");
        Console.WriteLine(trie.Search("app"));
    }
}
