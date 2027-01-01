#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.isPalindrome(121) == true);
    assert(test.isPalindrome(-121) == false);
    assert(test.isPalindrome(10) == false);
    assert(test.isPalindrome(0) == true);
    assert(test.isPalindrome(7) == true);
    assert(test.isPalindrome(1221) == true);
    assert(test.isPalindrome(1231) == false);
    assert(test.isPalindrome(2147483647) == false);

    assert(test.isPalindrome(1001) == true); // Zeros in the middle
    assert(test.isPalindrome(1000021) == false);
    assert(test.isPalindrome(1000030001) == false);
    assert(test.isPalindrome(2147447412) == true); // The biggest palindrome that fits in 32 bits
    assert(test.isPalindrome(1234567899) == false); // Doesn't fit in 32 bits once reversed

    std::cout << "All tests passed!" << std::endl;
}
