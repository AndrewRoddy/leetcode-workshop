#include <algorithm>
#include <cassert>
#include <iostream>
#include <string>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// The answer can be in any order, so sort before comparing
template <typename T>
std::vector<T> sorted(std::vector<T> items) {
    std::sort(items.begin(), items.end());
    return items;
}

int main() {
    Solution test;

    assert((sorted(test.letterCasePermutation("a1b2")) == sorted(std::vector<std::string>{"a1b2", "a1B2", "A1b2", "A1B2"})));
    assert((sorted(test.letterCasePermutation("3z4")) == sorted(std::vector<std::string>{"3z4", "3Z4"})));

    assert((sorted(test.letterCasePermutation("12345")) == sorted(std::vector<std::string>{"12345"}))); // No letters
    assert((sorted(test.letterCasePermutation("C")) == sorted(std::vector<std::string>{"c", "C"})));
    assert((sorted(test.letterCasePermutation("Ab")) == sorted(std::vector<std::string>{"ab", "aB", "Ab", "AB"})));

    std::cout << "All tests passed!" << std::endl;
}
