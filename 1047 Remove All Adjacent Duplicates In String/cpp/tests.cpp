#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.removeDuplicates("abbaca") == "ca");
    assert(test.removeDuplicates("azxxzy") == "ay");

    assert(test.removeDuplicates("a") == "a");
    assert(test.removeDuplicates("aa") == "");
    assert(test.removeDuplicates("aaa") == "a"); // Only two are removed at a time
    assert(test.removeDuplicates("abccba") == "");
    assert(test.removeDuplicates("abc") == "abc");

    // About 100,000 letters, the most LeetCode allows. Everything between z and y cancels out from the middle
    // Starting over after every removal takes billions of steps
    std::string first, second;
    for (int i = 0; i < 24999; ++i) {
        first += "ab";
        second += "ba";
    }
    assert(test.removeDuplicates("z" + first + second + "y") == "zy");

    std::cout << "All tests passed!" << std::endl;
}
