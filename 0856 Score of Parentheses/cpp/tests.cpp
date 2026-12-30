#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.scoreOfParentheses("()") == 1);
    assert(test.scoreOfParentheses("(())") == 2);
    assert(test.scoreOfParentheses("()()") == 2);

    assert(test.scoreOfParentheses("(()(()))") == 6); // 2 * (1 + 2 * 1)
    assert(test.scoreOfParentheses("((()))()") == 5);
    assert(test.scoreOfParentheses("(()())") == 4);

    std::cout << "All tests passed!" << std::endl;
}
