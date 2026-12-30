#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.maximumScore(2, 4, 6) == 6);
    assert(test.maximumScore(4, 4, 6) == 7);
    assert(test.maximumScore(1, 8, 8) == 8);

    assert(test.maximumScore(1, 1, 1) == 1);
    assert(test.maximumScore(1, 1, 100) == 2); // One huge pile
    assert(test.maximumScore(100, 1, 1) == 2);
    assert(test.maximumScore(100000, 100000, 100000) == 150000);

    std::cout << "All tests passed!" << std::endl;
}
