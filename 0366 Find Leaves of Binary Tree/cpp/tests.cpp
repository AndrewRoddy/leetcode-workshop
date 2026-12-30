#include <algorithm>
#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// Each group can be in any order, so sort before comparing
template <typename T>
std::vector<std::vector<T>> sorted(std::vector<std::vector<T>> groups) {
    for (auto& group : groups) std::sort(group.begin(), group.end());
    return groups;
}

int main() {
    Solution test;

    assert((sorted(test.findLeaves(makeTree({1, 2, 3, 4, 5}))) == sorted(std::vector<std::vector<int>>{{4, 5, 3}, {2}, {1}})));
    assert((sorted(test.findLeaves(makeTree({1}))) == sorted(std::vector<std::vector<int>>{{1}})));

    assert((sorted(test.findLeaves(makeTree({1, 2, null, 3}))) == sorted(std::vector<std::vector<int>>{{3}, {2}, {1}})));
    assert((sorted(test.findLeaves(makeTree({1, 2, 3}))) == sorted(std::vector<std::vector<int>>{{2, 3}, {1}})));
    assert((sorted(test.findLeaves(makeTree({1, 2, 3, null, 4, null, null, 5}))) == sorted(std::vector<std::vector<int>>{{5, 3}, {4}, {2}, {1}})));

    std::cout << "All tests passed!" << std::endl;
}
