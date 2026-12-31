#include <iostream>
#include "tree.h"

class Solution {
public:
    int findBottomLeftValue(TreeNode* root) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::cout << test.findBottomLeftValue(makeTree({2, 1, 3})) << std::endl;
}
#endif
