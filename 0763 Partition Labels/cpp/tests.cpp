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

    std::cout << "All tests passed!" << std::endl;
}
