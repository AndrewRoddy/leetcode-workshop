#pragma once
#include <iostream>
#include <optional>
#include <queue>
#include <vector>

// LeetCode's tree node
struct TreeNode {
    int val;
    TreeNode *left;
    TreeNode *right;
    TreeNode() : val(0), left(nullptr), right(nullptr) {}
    TreeNode(int x) : val(x), left(nullptr), right(nullptr) {}
    TreeNode(int x, TreeNode *left, TreeNode *right) : val(x), left(left), right(right) {}
};

inline constexpr auto null = std::nullopt;

// Builds a tree from LeetCode's format, like {4, 2, 7, null, 3}
inline TreeNode* makeTree(std::vector<std::optional<int>> values) {
    if (values.empty() || !values[0]) return nullptr;
    TreeNode* root = new TreeNode(*values[0]);
    std::queue<TreeNode*> parents;
    parents.push(root);
    for (size_t i = 1; i < values.size(); i += 2) {
        TreeNode* parent = parents.front();
        parents.pop();
        if (values[i]) parents.push(parent->left = new TreeNode(*values[i]));
        if (i + 1 < values.size() && values[i + 1]) parents.push(parent->right = new TreeNode(*values[i + 1]));
    }
    return root;
}

inline bool sameTree(TreeNode* a, TreeNode* b) {
    if (!a || !b) return a == b;
    return a->val == b->val && sameTree(a->left, b->left) && sameTree(a->right, b->right);
}

// Prints the root, then the left side and right side in brackets
inline void printTree(TreeNode* root, bool top = true) {
    if (!root) std::cout << "null";
    else {
        std::cout << root->val;
        if (root->left || root->right) {
            std::cout << " (";
            printTree(root->left, false);
            std::cout << ", ";
            printTree(root->right, false);
            std::cout << ")";
        }
    }
    if (top) std::cout << std::endl;
}
