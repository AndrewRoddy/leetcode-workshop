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

    assert(test.isPalindrome(makeList({1, 2, 1, 2})) == false); // The halves match, but not backwards
    assert(test.isPalindrome(makeList({1, 0, 0})) == false);
    assert(test.isPalindrome(makeList({1, 0, 2})) == false);

    { // Biggest
        // 100,000 nodes, the most LeetCode allows
        std::vector<int> values;
        for (int i = 0; i < 100000; ++i) values.push_back(i < 50000 ? i % 10 : (99999 - i) % 10);
        assert(test.isPalindrome(makeList(values)) == true);
    }

    { // One different
        // Only the last node is different
        std::vector<int> values;
        for (int i = 0; i < 100000; ++i) values.push_back(i == 99999 ? 1 : 0);
        assert(test.isPalindrome(makeList(values)) == false);
    }

    std::cout << "All tests passed!" << std::endl;
}
