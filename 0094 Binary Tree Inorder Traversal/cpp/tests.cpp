#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert((test.inorderTraversal(makeTree({1, null, 2, 3})) == std::vector<int>{1, 3, 2}));
    assert((test.inorderTraversal(makeTree({1, 2, 3, 4, 5, null, 8, null, null, 6, 7, 9})) == std::vector<int>{4, 2, 6, 5, 7, 1, 3, 9, 8}));
    assert((test.inorderTraversal(makeTree({})) == std::vector<int>{}));
    assert((test.inorderTraversal(makeTree({1})) == std::vector<int>{1}));

    assert((test.inorderTraversal(makeTree({4, 2, 6, 1, 3, 5, 7})) == std::vector<int>{1, 2, 3, 4, 5, 6, 7})); // A search tree comes out sorted
    assert((test.inorderTraversal(makeTree({3, 2, null, 1})) == std::vector<int>{1, 2, 3}));
    assert((test.inorderTraversal(makeTree({1, 1, 1})) == std::vector<int>{1, 1, 1}));

    // 100 nodes in one long chain, the most LeetCode allows
    std::vector<std::optional<int>> left = {100}, right = {1};
    std::vector<int> up;
    for (int i = 1; i <= 100; ++i) {
        up.push_back(i);
        if (i == 100) break;
        left.push_back(100 - i);
        left.push_back(null);
        right.push_back(null);
        right.push_back(i + 1);
    }
    assert(test.inorderTraversal(makeTree(left)) == up);
    assert(test.inorderTraversal(makeTree(right)) == up);

    std::cout << "All tests passed!" << std::endl;
}
