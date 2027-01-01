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

    [Fact]
    public void MiddleOfAWord()
    {
        var trie = new Trie();
        trie.Insert("apple");
        Assert.False(trie.StartsWith("pple")); // Has to be the start
        Assert.False(trie.Search("pple"));
        Assert.True(trie.StartsWith("apple"));
        Assert.False(trie.StartsWith("apples"));
        trie.Insert("apple");
        Assert.True(trie.Search("apple"));
    }

    [Fact]
    public void LongestWord()
    {
        // 2000 letters, the most LeetCode allows
        var trie = new Trie();
        trie.Insert(new string('a', 2000));
        Assert.True(trie.Search(new string('a', 2000)));
        Assert.False(trie.Search(new string('a', 1999)));
        Assert.True(trie.StartsWith(new string('a', 1999)));
        Assert.False(trie.StartsWith(new string('a', 1999) + "b"));
    }
}
