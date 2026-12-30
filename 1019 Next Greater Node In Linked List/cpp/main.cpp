#include <iostream>
#include <vector>
#include "list.h"

class Solution {
public:
    std::vector<int> nextLargerNodes(ListNode* head) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    for (auto item : test.nextLargerNodes(makeList({2, 1, 5}))) std::cout << item << " ";
    std::cout << std::endl;
}
#endif
