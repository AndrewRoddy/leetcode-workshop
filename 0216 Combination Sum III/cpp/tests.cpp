#include <algorithm>
#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// The answer can be in any order, inside and out, so sort before comparing
template <typename T>
std::vector<std::vector<T>> sorted(std::vector<std::vector<T>> groups) {
    for (auto& group : groups) std::sort(group.begin(), group.end());
    std::sort(groups.begin(), groups.end());
    return groups;
}

int main() {
    Solution test;

    assert((sorted(test.combinationSum3(3, 7)) == sorted(std::vector<std::vector<int>>{{1, 2, 4}})));
    assert((sorted(test.combinationSum3(3, 9)) == sorted(std::vector<std::vector<int>>{{1, 2, 6}, {1, 3, 5}, {2, 3, 4}})));
    assert((sorted(test.combinationSum3(4, 1)) == sorted(std::vector<std::vector<int>>{})));

    assert((sorted(test.combinationSum3(9, 45)) == sorted(std::vector<std::vector<int>>{{1, 2, 3, 4, 5, 6, 7, 8, 9}}))); // Uses every number
    assert((sorted(test.combinationSum3(2, 18)) == sorted(std::vector<std::vector<int>>{}))); // Can't use 9 twice
    assert((sorted(test.combinationSum3(2, 17)) == sorted(std::vector<std::vector<int>>{{8, 9}})));

    std::cout << "All tests passed!" << std::endl;
}
