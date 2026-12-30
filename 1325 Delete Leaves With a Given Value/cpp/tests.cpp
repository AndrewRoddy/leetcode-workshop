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

    std::cout << "All tests passed!" << std::endl;
}
