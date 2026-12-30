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

    std::cout << "All tests passed!" << std::endl;
}
