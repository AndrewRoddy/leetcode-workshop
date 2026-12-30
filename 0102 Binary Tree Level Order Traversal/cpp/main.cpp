#include <iostream>
#include <vector>
#include "tree.h"

class Solution {
public:
    std::vector<std::vector<int>> levelOrder(TreeNode* root) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    for (auto row : test.levelOrder(makeTree({3, 9, 20, null, null, 15, 7}))) {
        for (auto item : row) std::cout << item << " ";
        std::cout << std::endl;
    }
}
#endif
