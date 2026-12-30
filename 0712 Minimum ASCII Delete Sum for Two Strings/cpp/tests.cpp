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

    std::cout << "All tests passed!" << std::endl;
}
