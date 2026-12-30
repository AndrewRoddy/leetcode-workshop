#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.minAddToMakeValid("())") == 1);
    assert(test.minAddToMakeValid("(((") == 3);

    assert(test.minAddToMakeValid("()") == 0);
    assert(test.minAddToMakeValid(")(") == 2); // Even, but in the wrong order
    assert(test.minAddToMakeValid("()))((") == 4);

    std::cout << "All tests passed!" << std::endl;
}
