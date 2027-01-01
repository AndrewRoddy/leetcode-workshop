#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(sameTree(test.pruneTree(makeTree({1, null, 0, 0, 1})), makeTree({1, null, 0, null, 1})));
    assert(sameTree(test.pruneTree(makeTree({1, 0, 1, 0, 0, 0, 1})), makeTree({1, null, 1, null, 1})));
    assert(sameTree(test.pruneTree(makeTree({1, 1, 0, 1, 1, 0, 1, 0})), makeTree({1, 1, 0, 1, 1, null, 1})));

    assert(sameTree(test.pruneTree(makeTree({0})), makeTree({}))); // Nothing is left
    assert(sameTree(test.pruneTree(makeTree({0, 0, 0})), makeTree({})));
    assert(sameTree(test.pruneTree(makeTree({1})), makeTree({1})));
    assert(sameTree(test.pruneTree(makeTree({0, null, 1})), makeTree({0, null, 1})));

    assert(sameTree(test.pruneTree(makeTree({1, 0, 0, 0, 0, 0, 0})), makeTree({1})));
    assert(sameTree(test.pruneTree(makeTree({0, 0, 0, 0, 1})), makeTree({0, 0, null, null, 1}))); // The 1 keeps its parents

    { // Biggest
        // 200 nodes in one long chain, the most LeetCode allows
        std::vector<std::optional<int>> values = {1};
        for (int i = 1; i < 200; ++i) {
            values.push_back(null);
            values.push_back(i == 0 ? 1 : 0);
        }
        assert(sameTree(test.pruneTree(makeTree(values)), makeTree({1})));
    }

    { // Biggest kept
        // The 1 at the end keeps everything
        std::vector<std::optional<int>> values = {0};
        for (int i = 1; i < 200; ++i) {
            values.push_back(null);
            values.push_back(i == 199 ? 1 : 0);
        }
        std::vector<std::optional<int>> expected = {0};
        for (int i = 1; i < 200; ++i) {
            expected.push_back(null);
            expected.push_back(i == 199 ? 1 : 0);
        }
        assert(sameTree(test.pruneTree(makeTree(values)), makeTree(expected)));
    }

    std::cout << "All tests passed!" << std::endl;
}
