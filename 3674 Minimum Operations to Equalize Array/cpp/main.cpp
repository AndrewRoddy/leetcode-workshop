#include <vector>
#include <iostream>
#include <cassert>

class Solution {
public:
    int minOperations(std::vector<int>& nums) {
        bool equal = true;
        for (int i=1; i<nums.size(); ++i) {
            if (nums[i-1] != nums[i]) equal = false;    
        }
        if (equal==true) return 0;

        
        return 1;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<int> vec1 = {1,2};
    assert(test.minOperations(vec1) == 1);
    std::vector<int> vec2 = {5,5,5};
    assert(test.minOperations(vec2) == 0);
    std::cout << std::endl << "All tests passed!" << std::endl << std::endl;
}
#endif
