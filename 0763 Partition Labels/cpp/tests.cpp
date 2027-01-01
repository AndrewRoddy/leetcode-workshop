#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert((test.partitionLabels("ababcbacadefegdehijhklij") == std::vector<int>{9, 7, 8}));
    assert((test.partitionLabels("eccbbbbdec") == std::vector<int>{10}));

    assert((test.partitionLabels("a") == std::vector<int>{1}));
    assert((test.partitionLabels("abc") == std::vector<int>{1, 1, 1}));
    assert((test.partitionLabels("aaa") == std::vector<int>{3}));
    assert((test.partitionLabels("caedbdedda") == std::vector<int>{1, 9}));

    assert((test.partitionLabels("abcab") == std::vector<int>{5})); // The c is inside
    assert((test.partitionLabels("aabbcc") == std::vector<int>{2, 2, 2}));
    assert((test.partitionLabels("abacdc") == std::vector<int>{3, 3}));
    assert((test.partitionLabels("qiejxqfnqceocmy") == std::vector<int>{13, 1, 1}));

    { // Biggest
        // 500 letters, the most LeetCode allows
        std::string s;
        s.append(250, 'a');
        s.append(250, 'b');
        assert((test.partitionLabels(s) == std::vector<int>{250, 250}));
    }

    { // Biggest one part
        std::string s;
        for (int i = 0; i < 250; ++i) s += "ab";
        assert((test.partitionLabels(s) == std::vector<int>{500}));
    }

    std::cout << "All tests passed!" << std::endl;
}
