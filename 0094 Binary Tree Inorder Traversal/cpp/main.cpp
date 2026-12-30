#include <iostream>
#include <vector>
#include "tree.h"

class Solution {
public:
    std::vector<int> inorderTraversal(TreeNode* root) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    for (auto item : test.inorderTraversal(makeTree({1, null, 2, 3}))) std::cout << item << " ";
    std::cout << std::endl;
}
#endif
