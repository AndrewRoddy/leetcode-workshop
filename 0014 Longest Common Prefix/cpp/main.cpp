#include <iostream>
#include <string>
#include <vector>

class Solution {
public:
    std::string longestCommonPrefix(std::vector<std::string>& strs) {
        // code here
        return "";
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<std::string> strs = {"flower", "flow", "flight"};
    std::cout << test.longestCommonPrefix(strs) << std::endl;
}
#endif
