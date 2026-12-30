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

    std::cout << "All tests passed!" << std::endl;
}
