#include <iostream>
#include <vector>
#include "tree.h"

class Solution {
public:
    std::vector<int> distanceK(TreeNode* root, TreeNode* target, int k) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    TreeNode* root = makeTree({3, 5, 1, 6, 2, 0, 8, null, null, 7, 4});
    for (auto item : test.distanceK(root, root->left, 2)) std::cout << item << " ";
    std::cout << std::endl;
}
#endif
