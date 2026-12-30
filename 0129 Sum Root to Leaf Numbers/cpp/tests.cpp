#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.sumNumbers(makeTree({1, 2, 3})) == 25);
    assert(test.sumNumbers(makeTree({4, 9, 0, 5, 1})) == 1026);

    assert(test.sumNumbers(makeTree({0})) == 0);
    assert(test.sumNumbers(makeTree({7})) == 7);
    assert(test.sumNumbers(makeTree({0, 1})) == 1); // Starts with a 0
    assert(test.sumNumbers(makeTree({1, 2, null, 3, null, 4})) == 1234);

    std::cout << "All tests passed!" << std::endl;
}
