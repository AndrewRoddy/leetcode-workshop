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

    std::cout << "All tests passed!" << std::endl;
}
