#include <iostream>
#include <string>

class Solution {
public:
    bool isValid(std::string s) {
        // code here
        return false;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::cout << std::boolalpha << test.isValid("()") << std::endl;
}
#endif
