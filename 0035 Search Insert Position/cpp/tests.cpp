#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// searchInsert needs variables to reference, so this lets us pass values directly
int run(std::vector<int> nums, int target) {
    Solution test;
    return test.searchInsert(nums, target);
}

int main() {
    assert(run({1, 3, 5, 6}, 5) == 2);
    assert(run({1, 3, 5, 6}, 2) == 1);
    assert(run({1, 3, 5, 6}, 7) == 4);

    assert(run({1, 3, 5, 6}, 0) == 0); // At the start
    assert(run({1}, 1) == 0);
    assert(run({1}, 2) == 1);
    assert(run({-5, -2, 0, 4, 9}, 4) == 3);

    std::cout << "All tests passed!" << std::endl;
}
