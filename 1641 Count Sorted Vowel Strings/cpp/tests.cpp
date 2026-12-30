#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.countVowelStrings(1) == 5);
    assert(test.countVowelStrings(2) == 15);
    assert(test.countVowelStrings(33) == 66045);

    assert(test.countVowelStrings(3) == 35);
    assert(test.countVowelStrings(50) == 316251); // The largest n

    std::cout << "All tests passed!" << std::endl;
}
