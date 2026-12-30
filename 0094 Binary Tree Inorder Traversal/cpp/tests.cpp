#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert((test.inorderTraversal(makeTree({1, null, 2, 3})) == std::vector<int>{1, 3, 2}));
    assert((test.inorderTraversal(makeTree({})) == std::vector<int>{}));
    assert((test.inorderTraversal(makeTree({1})) == std::vector<int>{1}));

    assert((test.inorderTraversal(makeTree({4, 2, 6, 1, 3, 5, 7})) == std::vector<int>{1, 2, 3, 4, 5, 6, 7})); // A search tree comes out sorted
    assert((test.inorderTraversal(makeTree({3, 2, null, 1})) == std::vector<int>{1, 2, 3}));
    assert((test.inorderTraversal(makeTree({1, 1, 1})) == std::vector<int>{1, 1, 1}));

    std::cout << "All tests passed!" << std::endl;
}
