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

    assert(test.isValid("){") == false);
    assert(test.isValid("}{") == false); // One of each, in the wrong order
    assert(test.isValid("()]") == false); // An extra one at the end
    assert(test.isValid("[({})]") == true);
    assert(test.isValid("(()") == false);

    { // Biggest
        // 10,000 brackets, the most LeetCode allows
        std::string s;
        s.append(5000, '(');
        s.append(5000, ')');
        assert(test.isValid(s) == true);
    }

    { // Biggest wrong end
        // Only the last bracket is wrong
        std::string s;
        s.append(5000, '(');
        s.append(4999, ')');
        s += "]";
        assert(test.isValid(s) == false);
    }

    std::cout << "All tests passed!" << std::endl;
}
