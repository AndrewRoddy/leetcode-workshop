#include <iostream>
#include "tree.h"

class Solution {
public:
    TreeNode* searchBST(TreeNode* root, int val) {
        // code here
        return nullptr;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    printTree(test.searchBST(makeTree({4, 2, 7, 1, 3}), 2));
}
#endif
