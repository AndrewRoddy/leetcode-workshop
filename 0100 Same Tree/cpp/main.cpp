#include <iostream>
#include "tree.h"

class Solution {
public:
    bool isSameTree(TreeNode* p, TreeNode* q) {
        // code here
        return false;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::cout << std::boolalpha << test.isSameTree(makeTree({1, 2, 3}), makeTree({1, 2, 3})) << std::endl;
}
#endif
