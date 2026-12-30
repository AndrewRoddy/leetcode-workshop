#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.checkPowersOfThree(12) == true);
    assert(test.checkPowersOfThree(91) == true);
    assert(test.checkPowersOfThree(21) == false);

    assert(test.checkPowersOfThree(1) == true);
    assert(test.checkPowersOfThree(2) == false); // Would need 1 twice
    assert(test.checkPowersOfThree(6) == false);
    assert(test.checkPowersOfThree(4782969) == true); // 3^14
    assert(test.checkPowersOfThree(10000000) == false);

    std::cout << "All tests passed!" << std::endl;
}
