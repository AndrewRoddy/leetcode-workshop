#include <iostream>
#include <vector>

class Solution {
public:
    int searchInsert(std::vector<int>& nums, int target) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<int> nums = {1, 3, 5, 6};
    std::cout << test.searchInsert(nums, 5) << std::endl;
}
#endif
