#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.checkIfCanBreak("abc", "xya") == true);
    assert(test.checkIfCanBreak("abe", "acd") == false);
    assert(test.checkIfCanBreak("leetcodee", "interview") == true);

    assert(test.checkIfCanBreak("a", "a") == true);
    assert(test.checkIfCanBreak("z", "a") == true); // s1 breaks s2
    assert(test.checkIfCanBreak("az", "bb") == false);

    std::cout << "All tests passed!" << std::endl;
}
