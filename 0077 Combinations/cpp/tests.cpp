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

    assert((sorted(test.combine(4, 2)) == sorted(std::vector<std::vector<int>>{{1, 2}, {1, 3}, {1, 4}, {2, 3}, {2, 4}, {3, 4}})));
    assert((sorted(test.combine(1, 1)) == sorted(std::vector<std::vector<int>>{{1}})));

    assert((sorted(test.combine(3, 3)) == sorted(std::vector<std::vector<int>>{{1, 2, 3}})));
    assert((sorted(test.combine(3, 1)) == sorted(std::vector<std::vector<int>>{{1}, {2}, {3}})));
    assert((sorted(test.combine(5, 4)) == sorted(std::vector<std::vector<int>>{{1, 2, 3, 4}, {1, 2, 3, 5}, {1, 2, 4, 5}, {1, 3, 4, 5}, {2, 3, 4, 5}})));

    assert((sorted(test.combine(2, 1)) == sorted(std::vector<std::vector<int>>{{1}, {2}})));
    assert((sorted(test.combine(6, 5)) == sorted(std::vector<std::vector<int>>{{1, 2, 3, 4, 5}, {1, 2, 3, 4, 6}, {1, 2, 3, 5, 6}, {1, 2, 4, 5, 6}, {1, 3, 4, 5, 6}, {2, 3, 4, 5, 6}})));
    assert((sorted(test.combine(20, 20)) == sorted(std::vector<std::vector<int>>{{1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20}}))); // All of them
    assert((sorted(test.combine(20, 1)) == sorted(std::vector<std::vector<int>>{{1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}, {18}, {19}, {20}})));

    std::cout << "All tests passed!" << std::endl;
}
