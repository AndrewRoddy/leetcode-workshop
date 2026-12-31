#include <iostream>
#include <vector>
#include "list.h"

class Solution {
public:
    std::vector<ListNode*> splitListToParts(ListNode* head, int k) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    for (ListNode* part : test.splitListToParts(makeList({1, 2, 3}), 5)) printList(part);
}
#endif
