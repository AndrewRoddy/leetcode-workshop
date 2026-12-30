#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.getHappyString(1, 3) == "c");
    assert(test.getHappyString(1, 4) == "");
    assert(test.getHappyString(3, 9) == "cab");

    assert(test.getHappyString(1, 1) == "a");
    assert(test.getHappyString(2, 7) == ""); // Just past the last one
    assert(test.getHappyString(2, 6) == "cb"); // The last one
    assert(test.getHappyString(10, 100) == "abacbabacb");

    std::cout << "All tests passed!" << std::endl;
}
