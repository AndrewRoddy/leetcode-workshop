#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert((test.nextLargerNodes(makeList({2, 1, 5})) == std::vector<int>{5, 5, 0}));
    assert((test.nextLargerNodes(makeList({2, 7, 4, 3, 5})) == std::vector<int>{7, 0, 5, 5, 0}));

    assert((test.nextLargerNodes(makeList({1})) == std::vector<int>{0}));
    assert((test.nextLargerNodes(makeList({3, 3, 3})) == std::vector<int>{0, 0, 0})); // Equal is not larger
    assert((test.nextLargerNodes(makeList({1, 2, 3})) == std::vector<int>{2, 3, 0}));
    assert((test.nextLargerNodes(makeList({3, 2, 1})) == std::vector<int>{0, 0, 0}));

    assert((test.nextLargerNodes(makeList({1, 7, 5, 1, 9, 2, 5, 1})) == std::vector<int>{7, 9, 9, 9, 0, 5, 0, 0}));
    assert((test.nextLargerNodes(makeList({5, 1, 3, 6})) == std::vector<int>{6, 3, 6, 0})); // The 3 isn't bigger than the 5

    { // Biggest
        // 10,000 nodes, the most LeetCode allows. Only the last one is bigger than the rest
        std::vector<int> values;
        for (int i = 0; i < 10000; ++i) values.push_back(i == 9999 ? 20000 : 10000 - i);
        std::vector<int> expected;
        for (int i = 0; i < 10000; ++i) expected.push_back(i == 9999 ? 0 : 20000);
        assert((test.nextLargerNodes(makeList(values)) == expected));
    }

    std::cout << "All tests passed!" << std::endl;
}
