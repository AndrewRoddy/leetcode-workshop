#include <iostream>
#include <vector>

class Solution {
public:
    std::vector<int> nextGreaterElements(std::vector<int>& nums) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<int> nums = {1, 2, 1};
    for (auto item : test.nextGreaterElements(nums)) std::cout << item << " ";
    std::cout << std::endl;
}
#endif
