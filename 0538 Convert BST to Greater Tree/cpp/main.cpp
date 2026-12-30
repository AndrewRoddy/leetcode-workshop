#include <iostream>
#include "tree.h"

class Solution {
public:
    TreeNode* convertBST(TreeNode* root) {
        // code here
        return nullptr;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    printTree(test.convertBST(makeTree({4, 1, 6, 0, 2, 5, 7, null, null, null, 3, null, null, null, 8})));
}
#endif
