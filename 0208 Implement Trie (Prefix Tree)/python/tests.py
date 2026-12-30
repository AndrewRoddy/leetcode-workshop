from main import Trie


def test_examples():
    trie = Trie()
    trie.insert("apple")
    assert trie.search("apple") is True
    assert trie.search("app") is False
    assert trie.startsWith("app") is True
    trie.insert("app")
    assert trie.search("app") is True


def test_empty_trie():
    trie = Trie()
    assert trie.search("a") is False
    assert trie.startsWith("a") is False


def test_shared_letters():
    trie = Trie()
    trie.insert("car")
    trie.insert("cat")
    trie.insert("dog")
    assert trie.search("cat") is True
    assert trie.search("cats") is False
    assert trie.startsWith("ca") is True
    assert trie.startsWith("cart") is False
    assert trie.startsWith("dog") is True  # A whole word counts
