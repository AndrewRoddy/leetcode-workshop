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

    assert(test.minAddToMakeValid("(()") == 1);
    assert(test.minAddToMakeValid("())(") == 2);
    assert(test.minAddToMakeValid("))((") == 4);
    assert(test.minAddToMakeValid("(())()") == 0);

    { // Biggest
        // 1000 brackets, the most LeetCode allows
        std::string s;
        s.append(500, ')');
        s.append(500, '(');
        assert(test.minAddToMakeValid(s) == 1000);
    }

    { // Biggest valid
        std::string s;
        s.append(500, '(');
        s.append(500, ')');
        assert(test.minAddToMakeValid(s) == 0);
    }

    std::cout << "All tests passed!" << std::endl;
}
