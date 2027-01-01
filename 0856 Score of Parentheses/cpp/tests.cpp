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

    assert(test.scoreOfParentheses("(())()") == 3);
    assert(test.scoreOfParentheses("((()()))") == 8);
    assert(test.scoreOfParentheses("()(())(()())") == 7);

    { // Deepest
        // 50 brackets, the most LeetCode allows. Doubles 24 times
        std::string s;
        s.append(25, '(');
        s.append(25, ')');
        assert(test.scoreOfParentheses(s) == 16777216);
    }

    { // Widest
        std::string s;
        for (int i = 0; i < 25; ++i) s += "()";
        assert(test.scoreOfParentheses(s) == 25);
    }

    std::cout << "All tests passed!" << std::endl;
}
