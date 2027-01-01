#include <algorithm>
#include <cassert>
#include <cmath>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

void inorder(TreeNode* root, std::vector<int>& values) {
    if (!root) return;
    inorder(root->left, values);
    values.push_back(root->val);
    inorder(root->right, values);
}

// Returns the height, or -1 if any node is unbalanced
int height(TreeNode* root) {
    if (!root) return 0;
    int left = height(root->left), right = height(root->right);
    if (left < 0 || right < 0 || std::abs(left - right) > 1) return -1;
    return 1 + std::max(left, right);
}

// Any balanced tree works, as long as it has the right values in order
bool isValid(TreeNode* root, std::vector<int> expected) {
    std::vector<int> values;
    inorder(root, values);
    return values == expected && height(root) >= 0;
}

int main() {
    Solution test;

    assert(isValid(test.balanceBST(makeTree({1, null, 2, null, 3, null, 4})), {1, 2, 3, 4}));
    assert(isValid(test.balanceBST(makeTree({2, 1, 3})), {1, 2, 3}));

    assert(isValid(test.balanceBST(makeTree({1})), {1}));
    assert(isValid(test.balanceBST(makeTree({5, 4, null, 3, null, 2, null, 1})), {1, 2, 3, 4, 5}));
    assert(isValid(test.balanceBST(makeTree({1, null, 7, 2, null, null, 6, 3, null, null, 5, 4})), {1, 2, 3, 4, 5, 6, 7})); // Zigzags down

    assert(isValid(test.balanceBST(makeTree({4, 3, null, 2, null, 1})), {1, 2, 3, 4}));

    { // Long chain
        std::vector<std::optional<int>> values = {1};
        for (int i = 1; i < 1000; ++i) {
            values.push_back(null);
            values.push_back(i + 1);
        }
        std::vector<int> expected;
        for (int i = 0; i < 1000; ++i) expected.push_back(i + 1);
        assert(isValid(test.balanceBST(makeTree(values)), expected));
    }

    { // Long chain left
        std::vector<std::optional<int>> values = {1000};
        for (int i = 1; i < 1000; ++i) {
            values.push_back(1000 - i);
            values.push_back(null);
        }
        std::vector<int> expected;
        for (int i = 0; i < 1000; ++i) expected.push_back(i + 1);
        assert(isValid(test.balanceBST(makeTree(values)), expected));
    }

    std::cout << "All tests passed!" << std::endl;
}
