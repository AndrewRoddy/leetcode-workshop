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

    std::cout << "All tests passed!" << std::endl;
}
