#include <iostream>
#include <vector>

class Solution {
public:
    std::vector<std::vector<int>> permute(std::vector<int>& nums) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<int> nums = {1, 2, 3};
    for (auto row : test.permute(nums)) {
        for (auto item : row) std::cout << item << " ";
        std::cout << std::endl;
    }
}
#endif
