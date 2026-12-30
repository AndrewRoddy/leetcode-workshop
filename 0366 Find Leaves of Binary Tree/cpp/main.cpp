#include <iostream>
#include <vector>
#include "tree.h"

class Solution {
public:
    std::vector<std::vector<int>> findLeaves(TreeNode* root) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    for (auto row : test.findLeaves(makeTree({1, 2, 3, 4, 5}))) {
        for (auto item : row) std::cout << item << " ";
        std::cout << std::endl;
    }
}
#endif
