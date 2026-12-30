#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// numberOfArithmeticSlices needs variables to reference, so this lets us pass values directly
int run(std::vector<int> nums) {
    Solution test;
    return test.numberOfArithmeticSlices(nums);
}

int main() {
    assert(run({1, 2, 3, 4}) == 3);
    assert(run({1}) == 0);

    assert(run({1, 2}) == 0);
    assert(run({7, 7, 7, 7}) == 3); // A difference of 0
    assert(run({1, 2, 3, 8, 9, 10}) == 2); // Two separate sections
    assert(run({9, 6, 3, 0, -3}) == 6);
    assert(run({1, 2, 4, 8}) == 0);

    std::cout << "All tests passed!" << std::endl;
}
