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

// combinationSum needs variables to reference, so this lets us pass values directly
std::vector<std::vector<int>> run(std::vector<int> candidates, int target) {
    Solution test;
    return test.combinationSum(candidates, target);
}

int main() {
    assert((sorted(run({2, 3, 6, 7}, 7)) == sorted(std::vector<std::vector<int>>{{2, 2, 3}, {7}})));
    assert((sorted(run({2, 3, 5}, 8)) == sorted(std::vector<std::vector<int>>{{2, 2, 2, 2}, {2, 3, 3}, {3, 5}})));
    assert((sorted(run({2}, 1)) == sorted(std::vector<std::vector<int>>{})));

    assert((sorted(run({5}, 5)) == sorted(std::vector<std::vector<int>>{{5}})));
    assert((sorted(run({7, 3, 2}, 7)) == sorted(std::vector<std::vector<int>>{{2, 2, 3}, {7}}))); // The candidates aren't always sorted
    assert((sorted(run({4, 6}, 9)) == sorted(std::vector<std::vector<int>>{})));

    std::cout << "All tests passed!" << std::endl;
}
