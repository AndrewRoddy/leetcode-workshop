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

    std::cout << "All tests passed!" << std::endl;
}
