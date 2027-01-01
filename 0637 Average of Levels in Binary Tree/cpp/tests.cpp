#include <cassert>
#include <cmath>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// Decimals can be off by a tiny amount
bool isClose(std::vector<double> a, std::vector<double> b) {
    if (a.size() != b.size()) return false;
    for (size_t i = 0; i < a.size(); ++i) {
        if (std::abs(a[i] - b[i]) > 1e-5) return false;
    }
    return true;
}

int main() {
    Solution test;

    assert(isClose(test.averageOfLevels(makeTree({3, 9, 20, null, null, 15, 7})), {3.0, 14.5, 11.0}));
    assert(isClose(test.averageOfLevels(makeTree({3, 9, 20, 15, 7})), {3.0, 14.5, 11.0}));

    assert(isClose(test.averageOfLevels(makeTree({5})), {5.0}));
    assert(isClose(test.averageOfLevels(makeTree({1, -1, -2})), {1.0, -1.5}));
    assert(isClose(test.averageOfLevels(makeTree({1, 2147483647, 2147483647})), {1.0, 2147483647.0})); // The sum doesn't fit in 32 bits

    // A full tree with 13 levels and 8191 nodes, close to LeetCode's limit of 10000
    // Each level goes from its first number to one less than double that, like 4 to 7
    std::vector<std::optional<int>> counting;
    for (int i = 1; i <= 8191; ++i) counting.push_back(i);
    std::vector<double> averages;
    for (int first = 1; first <= 4096; first *= 2) averages.push_back((first + first * 2 - 1) / 2.0);
    assert(isClose(test.averageOfLevels(makeTree(counting)), averages));

    // The biggest and smallest values allowed, which need more than 32 bits to add up
    std::vector<std::optional<int>> biggest(8191, 2147483647), smallest(8191, -2147483647 - 1);
    assert(isClose(test.averageOfLevels(makeTree(biggest)), std::vector<double>(13, 2147483647.0)));
    assert(isClose(test.averageOfLevels(makeTree(smallest)), std::vector<double>(13, -2147483648.0)));

    std::cout << "All tests passed!" << std::endl;
}
