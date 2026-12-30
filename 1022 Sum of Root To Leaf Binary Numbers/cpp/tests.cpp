#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.sumRootToLeaf(makeTree({1, 0, 1, 0, 1, 0, 1})) == 22);
    assert(test.sumRootToLeaf(makeTree({0})) == 0);

    assert(test.sumRootToLeaf(makeTree({1})) == 1);
    assert(test.sumRootToLeaf(makeTree({1, 1})) == 3); // Only one leaf
    assert(test.sumRootToLeaf(makeTree({1, null, 0})) == 2);
    assert(test.sumRootToLeaf(makeTree({0, 1, 0, null, 1})) == 3); // Starts with a 0

    std::cout << "All tests passed!" << std::endl;
}
