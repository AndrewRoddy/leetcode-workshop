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

    assert(run({1, 3}, 2) == 1);
    assert(run({1, 3, 5}, 1) == 0);
    assert(run({1, 3, 5}, 5) == 2);
    assert(run({-10000, 10000}, 0) == 1);

    { // Biggest
        // 10,000 numbers, the most LeetCode allows
        std::vector<int> nums;
        for (int i = 0; i < 10000; ++i) nums.push_back(i * 2 - 10000);
        assert(run(nums, 9998) == 9999);
    }

    { // Biggest missing
        // 1 isn't there, but it would go right after the 0
        std::vector<int> nums;
        for (int i = 0; i < 10000; ++i) nums.push_back(i * 2 - 10000);
        assert(run(nums, 1) == 5001);
    }

    std::cout << "All tests passed!" << std::endl;
}
