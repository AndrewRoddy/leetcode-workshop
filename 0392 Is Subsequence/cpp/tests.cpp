#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.isSubsequence("abc", "ahbgdc") == true);
    assert(test.isSubsequence("axc", "ahbgdc") == false);

    assert(test.isSubsequence("", "abc") == true);
    assert(test.isSubsequence("a", "") == false);
    assert(test.isSubsequence("", "") == true);
    assert(test.isSubsequence("acb", "ahbgdc") == false); // Right letters, wrong order
    assert(test.isSubsequence("aa", "a") == false);

    assert(test.isSubsequence("aaa", "aabaa") == true);
    assert(test.isSubsequence("aaaaa", "aabaa") == false); // One a short
    assert(test.isSubsequence("b", "abc") == true);
    assert(test.isSubsequence("abc", "abcd") == true);

    { // Biggest
        // The longest strings LeetCode allows
        std::string s;
        s.append(50, 'a');
        s.append(50, 'b');
        std::string t;
        t.append(5000, 'a');
        t.append(5000, 'b');
        assert(test.isSubsequence(s, t) == true);
    }

    { // Biggest wrong order
        std::string s;
        s.append(50, 'b');
        s.append(50, 'a');
        std::string t;
        t.append(5000, 'a');
        t.append(5000, 'b');
        assert(test.isSubsequence(s, t) == false);
    }

    std::cout << "All tests passed!" << std::endl;
}
