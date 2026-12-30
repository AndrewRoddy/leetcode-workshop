#include <iostream>
#include <string>

class Trie {
public:
    Trie() {
        // code here
    }

    void insert(std::string word) {
        // code here
    }

    bool search(std::string word) {
        // code here
        return false;
    }

    bool startsWith(std::string prefix) {
        // code here
        return false;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Trie trie;
    trie.insert("apple");
    std::cout << std::boolalpha << trie.search("apple") << std::endl;
    std::cout << std::boolalpha << trie.search("app") << std::endl;
    std::cout << std::boolalpha << trie.startsWith("app") << std::endl;
    trie.insert("app");
    std::cout << std::boolalpha << trie.search("app") << std::endl;
}
#endif
