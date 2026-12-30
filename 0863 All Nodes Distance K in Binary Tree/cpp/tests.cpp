#include <algorithm>
#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

TreeNode* findNode(TreeNode* root, int value) {
    if (!root || root->val == value) return root;
    TreeNode* left = findNode(root->left, value);
    return left ? left : findNode(root->right, value);
}

// target has to be a node from the tree, so this finds it by value
// The answer can be in any order, so it is sorted too
std::vector<int> run(std::vector<std::optional<int>> values, int target, int k) {
    Solution test;
    TreeNode* root = makeTree(values);
    std::vector<int> result = test.distanceK(root, findNode(root, target), k);
    std::sort(result.begin(), result.end());
    return result;
}

int main() {
    assert((run({3, 5, 1, 6, 2, 0, 8, null, null, 7, 4}, 5, 2) == std::vector<int>{1, 4, 7}));
    assert((run({1}, 1, 3) == std::vector<int>{}));

    assert((run({3, 5, 1, 6, 2, 0, 8, null, null, 7, 4}, 5, 0) == std::vector<int>{5})); // Zero steps away is the node itself
    assert((run({3, 5, 1, 6, 2, 0, 8, null, null, 7, 4}, 7, 3) == std::vector<int>{3, 6}));
    assert((run({0, 1, null, 3, 2}, 2, 1) == std::vector<int>{1}));
    assert((run({1, 2, null, 3}, 1, 2) == std::vector<int>{3}));

    std::cout << "All tests passed!" << std::endl;
}
