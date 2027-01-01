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

    assert(isValid(test.insertIntoBST(makeTree({5, 3, 8, 2, 4, 7, 9}), 6), {2, 3, 4, 5, 6, 7, 8, 9}));
    assert(isValid(test.insertIntoBST(makeTree({100, 50}), 75), {50, 75, 100}));

    { // Long chain
        // Every even number, so 999 goes in the middle
        std::vector<std::optional<int>> values = {0};
        for (int i = 1; i < 1000; ++i) {
            values.push_back(null);
            values.push_back(i * 2);
        }
        std::vector<int> expected;
        for (int i = 0; i < 1001; ++i) expected.push_back(i < 500 ? i * 2 : i == 500 ? 999 : i * 2 - 2);
        assert(isValid(test.insertIntoBST(makeTree(values), 999), expected));
    }

    std::cout << "All tests passed!" << std::endl;
}
