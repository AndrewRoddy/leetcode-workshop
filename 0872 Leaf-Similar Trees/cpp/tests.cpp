#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.leafSimilar(makeTree({3, 5, 1, 6, 2, 9, 8, null, null, 7, 4}), makeTree({3, 5, 1, 6, 7, 4, 2, null, null, null, null, null, null, 9, 8})) == true);
    assert(test.leafSimilar(makeTree({1, 2, 3}), makeTree({1, 3, 2})) == false);

    assert(test.leafSimilar(makeTree({1}), makeTree({1})) == true);
    assert(test.leafSimilar(makeTree({1}), makeTree({2})) == false);
    assert(test.leafSimilar(makeTree({1, 2}), makeTree({5, null, 2})) == true); // Different shapes, same leaf
    assert(test.leafSimilar(makeTree({1, 2, 3}), makeTree({1, 2})) == false); // One has an extra leaf

    assert(test.leafSimilar(makeTree({3, 1, 12}), makeTree({3, 11, 2})) == false); // 1, 12 and 11, 2 look the same when joined together
    assert(test.leafSimilar(makeTree({1, 2, 3, 4, 5}), makeTree({1, 4, 2, null, null, 5, 3})) == true);

    { // Big
        // Full trees of 127 nodes, where only the last leaf is different
        std::vector<std::optional<int>> values1;
        for (int i = 0; i < 127; ++i) values1.push_back(i);
        std::vector<std::optional<int>> values2;
        for (int i = 0; i < 127; ++i) values2.push_back(i < 126 ? i : 0);
        assert(test.leafSimilar(makeTree(values1), makeTree(values2)) == false);
    }

    std::cout << "All tests passed!" << std::endl;
}
