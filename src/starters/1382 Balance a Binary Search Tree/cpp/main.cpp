#include <iostream>
#include "tree.h"

class Solution {
public:
    TreeNode* balanceBST(TreeNode* root) {
        // code here
        return nullptr;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    printTree(test.balanceBST(makeTree({1, null, 2, null, 3, null, 4})));
}
#endif
