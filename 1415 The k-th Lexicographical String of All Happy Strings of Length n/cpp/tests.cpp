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

    assert(test.getHappyString(3, 1) == "aba");
    assert(test.getHappyString(3, 12) == "cbc"); // The last one
    assert(test.getHappyString(3, 13) == ""); // Just past the last one
    assert(test.getHappyString(3, 5) == "bab"); // The first one that starts with b
    assert(test.getHappyString(10, 1) == "ababababab");

    std::cout << "All tests passed!" << std::endl;
}
