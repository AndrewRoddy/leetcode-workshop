#include <iostream>
#include <vector>
#include "tree.h"

class Solution {
public:
    std::vector<int> getAllElements(TreeNode* root1, TreeNode* root2) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    for (auto item : test.getAllElements(makeTree({2, 1, 4}), makeTree({1, 0, 3}))) std::cout << item << " ";
    std::cout << std::endl;
}
#endif
