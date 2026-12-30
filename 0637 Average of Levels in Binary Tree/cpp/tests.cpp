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

    std::cout << "All tests passed!" << std::endl;
}
