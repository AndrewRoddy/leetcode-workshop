#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// waysToMakeFair needs variables to reference, so this lets us pass values directly
int run(std::vector<int> nums) {
    Solution test;
    return test.waysToMakeFair(nums);
}

int main() {
    assert(run({2, 1, 6, 4}) == 1);
    assert(run({1, 1, 1}) == 3);
    assert(run({1, 2, 3}) == 0);

    assert(run({5}) == 1); // An empty array is fair
    assert(run({3, 4}) == 0);
    assert(run({4, 1, 1, 2, 5, 1, 5, 4}) == 2);

    std::cout << "All tests passed!" << std::endl;
}
