#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.isSameTree(makeTree({1, 2, 3}), makeTree({1, 2, 3})) == true);
    assert(test.isSameTree(makeTree({1, 2}), makeTree({1, null, 2})) == false);
    assert(test.isSameTree(makeTree({1, 2, 1}), makeTree({1, 1, 2})) == false);

    assert(test.isSameTree(makeTree({}), makeTree({})) == true);
    assert(test.isSameTree(makeTree({}), makeTree({0})) == false);
    assert(test.isSameTree(makeTree({1}), makeTree({1, 2})) == false);
    assert(test.isSameTree(makeTree({1, 2, 3, null, 4}), makeTree({1, 2, 3, null, 5})) == false); // Only the last node differs

    assert(test.isSameTree(makeTree({1, 2, null, 3}), makeTree({1, 2, null, null, 3})) == false); // Same values, but the 3 is on the other side

    { // Biggest
        // 100 nodes in one long chain, the most LeetCode allows
        std::vector<std::optional<int>> values1 = {0};
        for (int i = 1; i < 100; ++i) {
            values1.push_back(null);
            values1.push_back(i);
        }
        std::vector<std::optional<int>> values2 = {0};
        for (int i = 1; i < 100; ++i) {
            values2.push_back(null);
            values2.push_back(i);
        }
        assert(test.isSameTree(makeTree(values1), makeTree(values2)) == true);
    }

    { // Mirrored
        // The same values, but on opposite sides
        std::vector<std::optional<int>> values1 = {0};
        for (int i = 1; i < 100; ++i) {
            values1.push_back(i);
            values1.push_back(null);
        }
        std::vector<std::optional<int>> values2 = {0};
        for (int i = 1; i < 100; ++i) {
            values2.push_back(null);
            values2.push_back(i);
        }
        assert(test.isSameTree(makeTree(values1), makeTree(values2)) == false);
    }

    std::cout << "All tests passed!" << std::endl;
}
