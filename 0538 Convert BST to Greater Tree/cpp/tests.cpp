#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(sameTree(test.convertBST(makeTree({4, 1, 6, 0, 2, 5, 7, null, null, null, 3, null, null, null, 8})), makeTree({30, 36, 21, 36, 35, 26, 15, null, null, null, 33, null, null, null, 8})));
    assert(sameTree(test.convertBST(makeTree({0, null, 1})), makeTree({1, null, 1})));

    assert(sameTree(test.convertBST(makeTree({})), makeTree({})));
    assert(sameTree(test.convertBST(makeTree({3, 2, 4, 1})), makeTree({7, 9, 4, 10})));
    assert(sameTree(test.convertBST(makeTree({-1, -3, 2})), makeTree({1, -2, 2}))); // Negative numbers

    std::cout << "All tests passed!" << std::endl;
}
