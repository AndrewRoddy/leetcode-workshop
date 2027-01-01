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

    { // Middle of a word
        Trie trie;
        trie.insert("apple");
        assert(trie.startsWith("pple") == false); // Has to be the start
        assert(trie.search("pple") == false);
        assert(trie.startsWith("apple") == true);
        assert(trie.startsWith("apples") == false);
        trie.insert("apple");
        assert(trie.search("apple") == true);
    }

    { // Longest word
        // 2000 letters, the most LeetCode allows
        Trie trie;
        trie.insert(std::string(2000, 'a'));
        assert(trie.search(std::string(2000, 'a')) == true);
        assert(trie.search(std::string(1999, 'a')) == false);
        assert(trie.startsWith(std::string(1999, 'a')) == true);
        assert(trie.startsWith(std::string(1999, 'a') + "b") == false);
    }

    std::cout << "All tests passed!" << std::endl;
}
