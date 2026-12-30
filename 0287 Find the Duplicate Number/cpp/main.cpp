#include <iostream>
#include <vector>

class Solution {
public:
    int findDuplicate(std::vector<int>& nums) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<int> nums = {1, 3, 4, 2, 2};
    std::cout << test.findDuplicate(nums) << std::endl;
}
#endif
