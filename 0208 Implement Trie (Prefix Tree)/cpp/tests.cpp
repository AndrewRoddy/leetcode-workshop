#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    { // Examples
        Trie trie;
        trie.insert("apple");
        assert(trie.search("apple") == true);
        assert(trie.search("app") == false);
        assert(trie.startsWith("app") == true);
        trie.insert("app");
        assert(trie.search("app") == true);
    }

    { // Empty trie
        Trie trie;
        assert(trie.search("a") == false);
        assert(trie.startsWith("a") == false);
    }

    { // Shared letters
        Trie trie;
        trie.insert("car");
        trie.insert("cat");
        trie.insert("dog");
        assert(trie.search("cat") == true);
        assert(trie.search("cats") == false);
        assert(trie.startsWith("ca") == true);
        assert(trie.startsWith("cart") == false);
        assert(trie.startsWith("dog") == true); // A whole word counts
    }

    std::cout << "All tests passed!" << std::endl;
}
