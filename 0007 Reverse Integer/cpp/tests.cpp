#include <cassert>
#include <iostream>
#include <climits>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.reverse(123) == 321);
    assert(test.reverse(-123) == -321);
    assert(test.reverse(120) == 21);
    assert(test.reverse(0) == 0);
    assert(test.reverse(-2147483412) == -2143847412);

    // Doesn't fit in 32 bits once reversed
    assert(test.reverse(1534236469) == 0);
    assert(test.reverse(INT_MAX) == 0);
    assert(test.reverse(INT_MIN) == 0);

    std::cout << "All tests passed!" << std::endl;
}
