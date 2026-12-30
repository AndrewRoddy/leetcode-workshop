#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert((test.preorderTraversal(makeTree({1, null, 2, 3})) == std::vector<int>{1, 2, 3}));
    assert((test.preorderTraversal(makeTree({})) == std::vector<int>{}));
    assert((test.preorderTraversal(makeTree({1})) == std::vector<int>{1}));

    assert((test.preorderTraversal(makeTree({4, 2, 6, 1, 3, 5, 7})) == std::vector<int>{4, 2, 1, 3, 6, 5, 7}));
    assert((test.preorderTraversal(makeTree({3, 2, null, 1})) == std::vector<int>{3, 2, 1}));
    assert((test.preorderTraversal(makeTree({-1, null, -2})) == std::vector<int>{-1, -2}));

    std::cout << "All tests passed!" << std::endl;
}
