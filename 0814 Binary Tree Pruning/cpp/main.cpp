#include <iostream>
#include "tree.h"

class Solution {
public:
    TreeNode* pruneTree(TreeNode* root) {
        // code here
        return nullptr;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    printTree(test.pruneTree(makeTree({1, null, 0, 0, 1})));
}
#endif
