#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.minimumDeleteSum("sea", "eat") == 231);
    assert(test.minimumDeleteSum("delete", "leet") == 403);

    assert(test.minimumDeleteSum("abc", "abc") == 0);
    assert(test.minimumDeleteSum("a", "b") == 195); // Nothing in common
    assert(test.minimumDeleteSum("ab", "ba") == 194); // Keep the b, it costs more

    assert(test.minimumDeleteSum("a", "aa") == 97);
    assert(test.minimumDeleteSum("abcd", "dcba") == 588); // Keep the d, it costs the most
    assert(test.minimumDeleteSum("ccaccjp", "fwosarcwge") == 1399);

    { // Big
        // 500 letters each, with nothing in common. Too slow without saving earlier answers
        // LeetCode allows 1000, but that can crash recursive Python solutions on Windows
        std::string s1;
        s1.append(500, 'a');
        std::string s2;
        s2.append(500, 'b');
        assert(test.minimumDeleteSum(s1, s2) == 97500);
    }

    { // Big shared
        // Every a is shared, and nothing else is
        std::string s1;
        for (int i = 0; i < 250; ++i) s1 += "ab";
        std::string s2;
        for (int i = 0; i < 250; ++i) s2 += "ac";
        assert(test.minimumDeleteSum(s1, s2) == 49250);
    }

    std::cout << "All tests passed!" << std::endl;
}
