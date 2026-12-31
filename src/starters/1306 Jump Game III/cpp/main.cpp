#include <iostream>
#include <vector>

class Solution {
public:
    bool canReach(std::vector<int>& arr, int start) {
        // code here
        return false;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<int> arr = {4, 2, 3, 0, 3, 1, 2};
    std::cout << std::boolalpha << test.canReach(arr, 5) << std::endl;
}
#endif
