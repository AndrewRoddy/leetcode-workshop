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

    std::cout << "All tests passed!" << std::endl;
}
