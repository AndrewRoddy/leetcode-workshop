#include <iostream>
#include <vector>

class Solution {
public:
    int maxSumAfterPartitioning(std::vector<int>& arr, int k) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<int> arr = {1, 15, 7, 9, 2, 5, 10};
    std::cout << test.maxSumAfterPartitioning(arr, 3) << std::endl;
}
#endif
