#include <iostream>
#include "tree.h"

class Solution {
public:
    int sumRootToLeaf(TreeNode* root) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::cout << test.sumRootToLeaf(makeTree({1, 0, 1, 0, 1, 0, 1})) << std::endl;
}
#endif
