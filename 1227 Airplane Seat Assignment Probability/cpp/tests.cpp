#include <cassert>
#include <cmath>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// Decimals can be off by a tiny amount
bool isClose(double a, double b) {
    return std::abs(a - b) < 1e-5;
}

int main() {
    Solution test;

    assert(isClose(test.nthPersonGetsNthSeat(1), 1.0));
    assert(isClose(test.nthPersonGetsNthSeat(2), 0.5));

    assert(isClose(test.nthPersonGetsNthSeat(3), 0.5));
    assert(isClose(test.nthPersonGetsNthSeat(100000), 0.5));

    assert(isClose(test.nthPersonGetsNthSeat(10), 0.5));
    assert(isClose(test.nthPersonGetsNthSeat(99999), 0.5));

    std::cout << "All tests passed!" << std::endl;
}
