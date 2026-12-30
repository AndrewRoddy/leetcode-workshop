using Xunit;

public class Tests
{
    [Fact]
    public void Examples()
    {
        var trie = new Trie();
        trie.Insert("apple");
        Assert.True(trie.Search("apple"));
        Assert.False(trie.Search("app"));
        Assert.True(trie.StartsWith("app"));
        trie.Insert("app");
        Assert.True(trie.Search("app"));
    }

    [Fact]
    public void EmptyTrie()
    {
        var trie = new Trie();
        Assert.False(trie.Search("a"));
        Assert.False(trie.StartsWith("a"));
    }

    [Fact]
    public void SharedLetters()
    {
        var trie = new Trie();
        trie.Insert("car");
        trie.Insert("cat");
        trie.Insert("dog");
        Assert.True(trie.Search("cat"));
        Assert.False(trie.Search("cats"));
        Assert.True(trie.StartsWith("ca"));
        Assert.False(trie.StartsWith("cart"));
        Assert.True(trie.StartsWith("dog")); // A whole word counts
    }
}
