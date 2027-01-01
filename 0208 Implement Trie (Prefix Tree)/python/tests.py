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


def test_middle_of_a_word():
    trie = Trie()
    trie.insert("apple")
    assert trie.startsWith("pple") is False  # Has to be the start
    assert trie.search("pple") is False
    assert trie.startsWith("apple") is True
    assert trie.startsWith("apples") is False
    trie.insert("apple")
    assert trie.search("apple") is True


def test_longest_word():
    # 2000 letters, the most LeetCode allows
    trie = Trie()
    trie.insert("a" * 2000)
    assert trie.search("a" * 2000) is True
    assert trie.search("a" * 1999) is False
    assert trie.startsWith("a" * 1999) is True
    assert trie.startsWith("a" * 1999 + "b") is False
