#include <iostream>
#include <vector>

class Solution {
public:
    std::vector<std::vector<int>> combinationSum3(int k, int n) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    for (auto row : test.combinationSum3(3, 7)) {
        for (auto item : row) std::cout << item << " ";
        std::cout << std::endl;
    }
}
#endif
