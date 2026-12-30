#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.kthSmallest(makeTree({3, 1, 4, null, 2}), 1) == 1);
    assert(test.kthSmallest(makeTree({5, 3, 6, 2, 4, null, null, 1}), 3) == 3);

    assert(test.kthSmallest(makeTree({7}), 1) == 7);
    assert(test.kthSmallest(makeTree({5, 3, 6, 2, 4, null, null, 1}), 6) == 6); // The largest
    assert(test.kthSmallest(makeTree({1, null, 2, null, 3}), 2) == 2);

    std::cout << "All tests passed!" << std::endl;
}
