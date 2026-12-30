#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.findTarget(makeTree({5, 3, 6, 2, 4, null, 7}), 9) == true);
    assert(test.findTarget(makeTree({5, 3, 6, 2, 4, null, 7}), 28) == false);

    assert(test.findTarget(makeTree({1}), 2) == false); // Can't use the 1 twice
    assert(test.findTarget(makeTree({2, 1, 3}), 4) == true);
    assert(test.findTarget(makeTree({2, 1, 3}), 6) == false);
    assert(test.findTarget(makeTree({0, -2, 3}), 1) == true);

    std::cout << "All tests passed!" << std::endl;
}
