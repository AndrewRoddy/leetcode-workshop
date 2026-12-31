#include <iostream>
#include <vector>
#include "tree.h"

class Solution {
public:
    std::vector<int> rightSideView(TreeNode* root) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    for (auto item : test.rightSideView(makeTree({1, 2, 3, null, 5, null, 4}))) std::cout << item << " ";
    std::cout << std::endl;
}
#endif
