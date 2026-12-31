#include <iostream>
#include <vector>

class Solution {
public:
    void moveZeroes(std::vector<int>& nums) {
        // code here
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<int> nums = {0, 1, 0, 3, 12};
    test.moveZeroes(nums);
    for (auto item : nums) std::cout << item << " ";
    std::cout << std::endl;
}
#endif
