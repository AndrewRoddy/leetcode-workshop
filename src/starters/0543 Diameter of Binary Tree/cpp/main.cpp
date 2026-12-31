#include <iostream>
#include "tree.h"

class Solution {
public:
    int diameterOfBinaryTree(TreeNode* root) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::cout << test.diameterOfBinaryTree(makeTree({1, 2, 3, 4, 5})) << std::endl;
}
#endif
