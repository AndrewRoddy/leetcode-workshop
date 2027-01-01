#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.peopleAwareOfSecret(6, 2, 4) == 5);
    assert(test.peopleAwareOfSecret(4, 1, 3) == 6);

    // Everyone shares once then forgets, so only the newest two people know
    assert(test.peopleAwareOfSecret(5, 1, 2) == 2);

    // Nobody forgets in time, so it doubles every day: 2^(n-1) % (10^9 + 7)
    long long expected = 1;
    for (int day = 2; day <= 1000; ++day) expected = expected * 2 % 1000000007;
    assert(test.peopleAwareOfSecret(1000, 1, 1000) == expected);

    assert(test.peopleAwareOfSecret(2, 1, 2) == 2);
    assert(test.peopleAwareOfSecret(10, 3, 5) == 5);
    assert(test.peopleAwareOfSecret(1000, 500, 1000) == 501);
    assert(test.peopleAwareOfSecret(1000, 1, 2) == 2);

    std::cout << "All tests passed!" << std::endl;
}
