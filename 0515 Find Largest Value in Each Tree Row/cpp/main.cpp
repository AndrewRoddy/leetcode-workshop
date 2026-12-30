#include <iostream>
#include <vector>
#include "tree.h"

class Solution {
public:
    std::vector<int> largestValues(TreeNode* root) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    for (auto item : test.largestValues(makeTree({1, 3, 2, 5, 3, null, 9}))) std::cout << item << " ";
    std::cout << std::endl;
}
#endif
