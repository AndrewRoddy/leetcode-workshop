#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.findBottomLeftValue(makeTree({2, 1, 3})) == 1);
    assert(test.findBottomLeftValue(makeTree({1, 2, 3, 4, null, 5, 6, null, null, 7})) == 7);

    assert(test.findBottomLeftValue(makeTree({-1})) == -1);
    assert(test.findBottomLeftValue(makeTree({1, null, 2})) == 2); // Only a right side
    assert(test.findBottomLeftValue(makeTree({1, 2, 3, null, 4, 5})) == 4);

    std::cout << "All tests passed!" << std::endl;
}
