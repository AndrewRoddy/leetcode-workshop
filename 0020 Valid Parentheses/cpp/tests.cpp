#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.isValid("()") == true);
    assert(test.isValid("()[]{}") == true);
    assert(test.isValid("(]") == false);
    assert(test.isValid("([])") == true);

    assert(test.isValid("(") == false); // Never closed
    assert(test.isValid(")") == false);
    assert(test.isValid("([)]") == false); // Closed in the wrong order
    assert(test.isValid("((") == false);
    assert(test.isValid("{[()()]}") == true);

    std::cout << "All tests passed!" << std::endl;
}
