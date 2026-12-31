#include <iostream>
#include "tree.h"

class Solution {
public:
    TreeNode* insertIntoBST(TreeNode* root, int val) {
        // code here
        return nullptr;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    printTree(test.insertIntoBST(makeTree({4, 2, 7, 1, 3}), 5));
}
#endif
