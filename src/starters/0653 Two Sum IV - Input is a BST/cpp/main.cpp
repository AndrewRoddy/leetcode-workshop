#include <iostream>
#include "tree.h"

class Solution {
public:
    bool findTarget(TreeNode* root, int k) {
        // code here
        return false;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::cout << std::boolalpha << test.findTarget(makeTree({5, 3, 6, 2, 4, null, 7}), 9) << std::endl;
}
#endif
