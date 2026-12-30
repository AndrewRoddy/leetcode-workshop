#include <iostream>
#include "tree.h"

class Solution {
public:
    int kthSmallest(TreeNode* root, int k) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::cout << test.kthSmallest(makeTree({3, 1, 4, null, 2}), 1) << std::endl;
}
#endif
