#include <iostream>
#include <vector>

class Solution {
public:
    bool validateStackSequences(std::vector<int>& pushed, std::vector<int>& popped) {
        // code here
        return false;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<int> pushed = {1, 2, 3, 4, 5};
    std::vector<int> popped = {4, 5, 3, 2, 1};
    std::cout << std::boolalpha << test.validateStackSequences(pushed, popped) << std::endl;
}
#endif
