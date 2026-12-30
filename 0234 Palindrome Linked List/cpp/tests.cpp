#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.isPalindrome(makeList({1, 2, 2, 1})) == true);
    assert(test.isPalindrome(makeList({1, 2})) == false);

    assert(test.isPalindrome(makeList({1})) == true);
    assert(test.isPalindrome(makeList({1, 2, 1})) == true);
    assert(test.isPalindrome(makeList({1, 2, 3, 1})) == false);
    assert(test.isPalindrome(makeList({1, 1, 2, 1})) == false);

    std::cout << "All tests passed!" << std::endl;
}
