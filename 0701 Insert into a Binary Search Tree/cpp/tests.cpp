#include <cassert>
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

// Any tree works, as long as it has the right values in order
bool isValid(TreeNode* root, std::vector<int> expected) {
    std::vector<int> values;
    inorder(root, values);
    return values == expected;
}

int main() {
    Solution test;

    assert(isValid(test.insertIntoBST(makeTree({4, 2, 7, 1, 3}), 5), {1, 2, 3, 4, 5, 7}));
    assert(isValid(test.insertIntoBST(makeTree({40, 20, 60, 10, 30, 50, 70}), 25), {10, 20, 25, 30, 40, 50, 60, 70}));
    assert(isValid(test.insertIntoBST(makeTree({}), 5), {5}));

    assert(isValid(test.insertIntoBST(makeTree({1}), 2), {1, 2}));
    assert(isValid(test.insertIntoBST(makeTree({5, 3, 8}), -4), {-4, 3, 5, 8})); // New smallest
    assert(isValid(test.insertIntoBST(makeTree({5, 3, 8}), 100), {3, 5, 8, 100})); // New largest

    std::cout << "All tests passed!" << std::endl;
}
