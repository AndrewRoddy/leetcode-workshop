#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert((test.getAllElements(makeTree({2, 1, 4}), makeTree({1, 0, 3})) == std::vector<int>{0, 1, 1, 2, 3, 4}));
    assert((test.getAllElements(makeTree({1, null, 8}), makeTree({8, 1})) == std::vector<int>{1, 1, 8, 8}));

    assert((test.getAllElements(makeTree({}), makeTree({})) == std::vector<int>{}));
    assert((test.getAllElements(makeTree({}), makeTree({5, 1, 7})) == std::vector<int>{1, 5, 7}));
    assert((test.getAllElements(makeTree({0, -10, 10}), makeTree({})) == std::vector<int>{-10, 0, 10}));
    assert((test.getAllElements(makeTree({2, 1, 3}), makeTree({5, 4, 6})) == std::vector<int>{1, 2, 3, 4, 5, 6}));

    std::cout << "All tests passed!" << std::endl;
}
