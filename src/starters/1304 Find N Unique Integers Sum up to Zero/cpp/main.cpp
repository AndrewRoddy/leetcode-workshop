#include <vector>
#include <iostream>
#include <cassert>

class Solution {
public:
    std::vector<int> sumZero(int n) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::cout << "{ "; for (int num : test.sumZero(5)) std::cout << num << " "; std::cout << "}" << std::endl;
}
#endif
