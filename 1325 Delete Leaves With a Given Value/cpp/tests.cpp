#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(sameTree(test.removeLeafNodes(makeTree({1, 2, 3, 2, null, 2, 4}), 2), makeTree({1, null, 3, null, 4})));
    assert(sameTree(test.removeLeafNodes(makeTree({1, 3, 3, 3, 2}), 3), makeTree({1, 3, null, null, 2})));
    assert(sameTree(test.removeLeafNodes(makeTree({1, 2, null, 2, null, 2}), 2), makeTree({1})));

    assert(sameTree(test.removeLeafNodes(makeTree({1, 1, 1}), 1), makeTree({}))); // Everything is deleted
    assert(sameTree(test.removeLeafNodes(makeTree({1, 2, 3}), 1), makeTree({1, 2, 3}))); // The 1 isn't a leaf
    assert(sameTree(test.removeLeafNodes(makeTree({5}), 4), makeTree({5})));

    assert(sameTree(test.removeLeafNodes(makeTree({1, 2, 2, 2, 2, 2, 2}), 2), makeTree({1}))); // Both sides disappear
    assert(sameTree(test.removeLeafNodes(makeTree({2, 2, 2, 2, 3}), 2), makeTree({2, 2, null, null, 3}))); // The 3 keeps its parents

    { // Long chain
        // Every 2 becomes a leaf once the one below it is gone
        std::vector<std::optional<int>> values = {1};
        for (int i = 1; i < 1000; ++i) {
            values.push_back(null);
            values.push_back(i == 0 ? 1 : 2);
        }
        assert(sameTree(test.removeLeafNodes(makeTree(values), 2), makeTree({1})));
    }

    { // Full tree
        std::vector<std::optional<int>> values;
        for (int i = 0; i < 1023; ++i) values.push_back(7);
        assert(sameTree(test.removeLeafNodes(makeTree(values), 7), makeTree({})));
    }

    std::cout << "All tests passed!" << std::endl;
}
