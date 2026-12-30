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

    std::cout << "All tests passed!" << std::endl;
}
