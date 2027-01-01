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

    assert(test.reverse(-10) == -1);
    assert(test.reverse(1000000003) == 0); // 3000000001 is too big
    assert(test.reverse(1463847412) == 2147483641); // Just fits
    assert(test.reverse(-1463847412) == -2147483641);
    assert(test.reverse(-1563847412) == 0);
    assert(test.reverse(900000) == 9);

    std::cout << "All tests passed!" << std::endl;
}
