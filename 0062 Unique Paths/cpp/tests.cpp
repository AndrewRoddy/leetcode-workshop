#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.uniquePaths(3, 7) == 28);
    assert(test.uniquePaths(3, 2) == 3);

    assert(test.uniquePaths(1, 1) == 1);
    assert(test.uniquePaths(1, 100) == 1); // One row
    assert(test.uniquePaths(10, 10) == 48620);
    assert(test.uniquePaths(16, 16) == 155117520); // Too slow without saving earlier answers

    assert(test.uniquePaths(100, 1) == 1); // One column
    assert(test.uniquePaths(2, 2) == 2);
    assert(test.uniquePaths(7, 3) == 28);
    assert(test.uniquePaths(23, 12) == 193536720);
    assert(test.uniquePaths(51, 9) == 1916797311); // Close to the limit of 32 bits

    std::cout << "All tests passed!" << std::endl;
}
