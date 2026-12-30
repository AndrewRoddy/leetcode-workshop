#include <iostream>
#include "tree.h"

class Solution {
public:
    bool leafSimilar(TreeNode* root1, TreeNode* root2) {
        // code here
        return false;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::cout << std::boolalpha << test.leafSimilar(makeTree({3, 5, 1, 6, 2, 9, 8, null, null, 7, 4}), makeTree({3, 5, 1, 6, 7, 4, 2, null, null, null, null, null, null, 9, 8})) << std::endl;
}
#endif
