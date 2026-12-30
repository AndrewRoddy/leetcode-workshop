#include <iostream>
#include <vector>
#include <cassert>

class Solution {
public:
    bool isPalindrome(int x) {
        // No negative numbers are palindromes
        if (x < 0) return false;

        // Puts numbers in an array
        std::vector<int> num;
        while (x > 0) {
            num.push_back(x%10);
            x /=10;
        }

        int final=num.size()-1; // The last number we are looking at
        // Checks numbers from either end to guarentee numbers are palindromes
        for (int i=0; i<num.size(); ++i) {
            if (num[i] != num[final]) return false;
            final--;
        }

        return true;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution sol;
    assert(sol.isPalindrome(121)  == true);
    assert(sol.isPalindrome(-121) == false);
    assert(sol.isPalindrome(10)   == false);
}
#endif
