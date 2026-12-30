#include <iostream>
#include <string>
#include "tree.h"

class Solution {
public:
    std::string tree2str(TreeNode* root) {
        // code here
        return "";
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::cout << test.tree2str(makeTree({1, 2, 3, 4})) << std::endl;
}
#endif
