#include <algorithm>
#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// The answer can be in any order, so sort before comparing
template <typename T>
std::vector<T> sorted(std::vector<T> items) {
    std::sort(items.begin(), items.end());
    return items;
}

// permute needs variables to reference, so this lets us pass values directly
std::vector<std::vector<int>> run(std::vector<int> nums) {
    Solution test;
    return test.permute(nums);
}

int main() {
    assert((sorted(run({1, 2, 3})) == sorted(std::vector<std::vector<int>>{{1, 2, 3}, {1, 3, 2}, {2, 1, 3}, {2, 3, 1}, {3, 1, 2}, {3, 2, 1}})));
    assert((sorted(run({0, 1})) == sorted(std::vector<std::vector<int>>{{0, 1}, {1, 0}})));
    assert((sorted(run({1})) == sorted(std::vector<std::vector<int>>{{1}})));

    assert((sorted(run({-1, 5})) == sorted(std::vector<std::vector<int>>{{-1, 5}, {5, -1}})));
    assert((sorted(run({0, -1, 1})) == sorted(std::vector<std::vector<int>>{{0, -1, 1}, {0, 1, -1}, {-1, 0, 1}, {-1, 1, 0}, {1, 0, -1}, {1, -1, 0}})));

    assert((sorted(run({1, 2, 3, 4})) == sorted(std::vector<std::vector<int>>{{1, 2, 3, 4}, {1, 2, 4, 3}, {1, 3, 2, 4}, {1, 3, 4, 2}, {1, 4, 2, 3}, {1, 4, 3, 2}, {2, 1, 3, 4}, {2, 1, 4, 3}, {2, 3, 1, 4}, {2, 3, 4, 1}, {2, 4, 1, 3}, {2, 4, 3, 1}, {3, 1, 2, 4}, {3, 1, 4, 2}, {3, 2, 1, 4}, {3, 2, 4, 1}, {3, 4, 1, 2}, {3, 4, 2, 1}, {4, 1, 2, 3}, {4, 1, 3, 2}, {4, 2, 1, 3}, {4, 2, 3, 1}, {4, 3, 1, 2}, {4, 3, 2, 1}})));

    std::cout << "All tests passed!" << std::endl;
}
