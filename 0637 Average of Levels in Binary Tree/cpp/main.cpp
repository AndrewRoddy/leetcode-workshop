#include <iostream>
#include <vector>
#include "tree.h"

class Solution {
public:
    std::vector<double> averageOfLevels(TreeNode* root) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    for (auto item : test.averageOfLevels(makeTree({3, 9, 20, null, null, 15, 7}))) std::cout << item << " ";
    std::cout << std::endl;
}
#endif
