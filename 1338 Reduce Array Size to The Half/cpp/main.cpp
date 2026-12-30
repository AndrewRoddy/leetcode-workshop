#include <iostream>
#include <vector>

class Solution {
public:
    int minSetSize(std::vector<int>& arr) {
        // code here
        return 0;
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<int> arr = {3, 3, 3, 3, 5, 5, 5, 2, 2, 7};
    std::cout << test.minSetSize(arr) << std::endl;
}
#endif
