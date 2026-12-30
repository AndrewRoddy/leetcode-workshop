#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(sameTree(test.bstToGst(makeTree({4, 1, 6, 0, 2, 5, 7, null, null, null, 3, null, null, null, 8})), makeTree({30, 36, 21, 36, 35, 26, 15, null, null, null, 33, null, null, null, 8})));
    assert(sameTree(test.bstToGst(makeTree({0, null, 1})), makeTree({1, null, 1})));

    assert(sameTree(test.bstToGst(makeTree({5})), makeTree({5})));
    assert(sameTree(test.bstToGst(makeTree({2, 1, 3})), makeTree({5, 6, 3})));
    assert(sameTree(test.bstToGst(makeTree({3, 2, null, 1})), makeTree({3, 5, null, 6})));

    std::cout << "All tests passed!" << std::endl;
}
