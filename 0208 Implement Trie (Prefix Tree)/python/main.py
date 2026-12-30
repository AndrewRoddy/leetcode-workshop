def main():
    trie = Trie()
    trie.insert("apple")
    print(trie.search("apple"))
    print(trie.search("app"))
    print(trie.startsWith("app"))
    trie.insert("app")
    print(trie.search("app"))


class Trie:
    def __init__(self):
        # code here
        pass

    def insert(self, word):
        """
        :type word: str
        :rtype: None
        """
        # code here
        pass

    def search(self, word):
        """
        :type word: str
        :rtype: bool
        """
        # code here
        return False

    def startsWith(self, prefix):
        """
        :type prefix: str
        :rtype: bool
        """
        # code here
        return False


if __name__ == "__main__":
    main()
