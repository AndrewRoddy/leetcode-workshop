#include <iostream>
#include "tree.h"

class Solution {
public:
    TreeNode* removeLeafNodes(TreeNode* root, int target) {
        // code here
        return nullptr;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    printTree(test.removeLeafNodes(makeTree({1, 2, 3, 2, null, 2, 4}), 2));
}
#endif
