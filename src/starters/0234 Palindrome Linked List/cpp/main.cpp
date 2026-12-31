#include <iostream>
#include "list.h"

class Solution {
public:
    bool isPalindrome(ListNode* head) {
        // code here
        return false;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::cout << std::boolalpha << test.isPalindrome(makeList({1, 2, 2, 1})) << std::endl;
}
#endif
