#include <algorithm>
#include <cassert>
#include <iostream>
#include <string>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// More than one answer is allowed
bool isOneOf(std::string result, std::vector<std::string> answers) {
    return std::find(answers.begin(), answers.end(), result) != answers.end();
}

int main() {
    Solution test;

    assert(isOneOf(test.minRemoveToMakeValid("lee(t(c)o)de)"), {"lee(t(c)o)de", "lee(t(c)ode)", "lee(t(co)de)"}));
    assert(isOneOf(test.minRemoveToMakeValid("a)b(c)d"), {"ab(c)d"}));
    assert(isOneOf(test.minRemoveToMakeValid("))(("), {""}));

    assert(isOneOf(test.minRemoveToMakeValid("abc"), {"abc"}));
    assert(isOneOf(test.minRemoveToMakeValid("(a(b(c)d)"), {"(a(bc)d)", "(ab(c)d)", "a(b(c)d)"}));
    assert(isOneOf(test.minRemoveToMakeValid(")a("), {"a"}));

    std::cout << "All tests passed!" << std::endl;
}
