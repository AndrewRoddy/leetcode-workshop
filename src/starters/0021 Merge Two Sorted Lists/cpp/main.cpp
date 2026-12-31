#include <iostream>
#include "list.h"

class Solution {
public:
    ListNode* mergeTwoLists(ListNode* list1, ListNode* list2) {
        // code here
        return nullptr;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    printList(test.mergeTwoLists(makeList({1, 2, 4}), makeList({1, 3, 4})));
}
#endif
