#include <iostream>
#include <vector>

class Solution {
public:
    std::vector<std::vector<int>> combinationSum(std::vector<int>& candidates, int target) {
        // code here
        return {};
    }
};

#ifndef TESTING // Skipped when tests.cpp includes this file

int main() {
    Solution test;
    std::vector<int> candidates = {2, 3, 6, 7};
    for (auto row : test.combinationSum(candidates, 7)) {
        for (auto item : row) std::cout << item << " ";
        std::cout << std::endl;
    }
}
#endif
