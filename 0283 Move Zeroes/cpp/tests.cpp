#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// Returns nums after it was changed in place
std::vector<int> run(std::vector<int> nums) {
    Solution test;
    test.moveZeroes(nums);
    return nums;
}

int main() {
    assert((run({0, 1, 0, 3, 12}) == std::vector<int>{1, 3, 12, 0, 0}));
    assert((run({0}) == std::vector<int>{0}));

    assert((run({1, 2, 3}) == std::vector<int>{1, 2, 3}));
    assert((run({0, 0, 1}) == std::vector<int>{1, 0, 0}));
    assert((run({4, 0}) == std::vector<int>{4, 0}));
    assert((run({-1, 0, -2, 0, -1}) == std::vector<int>{-1, -2, -1, 0, 0}));

    assert((run({0, 0}) == std::vector<int>{0, 0}));
    assert((run({0, 0, 1, 0, 0, 2}) == std::vector<int>{1, 2, 0, 0, 0, 0})); // Several zeros in a row

    { // Biggest
        // 10,000 numbers, the most LeetCode allows. Every other one is a zero
        std::vector<int> nums;
        for (int i = 0; i < 10000; ++i) nums.push_back(i % 2 == 1 ? i : 0);
        std::vector<int> expected;
        for (int i = 0; i < 10000; ++i) expected.push_back(i < 5000 ? i * 2 + 1 : 0);
        assert((run(nums) == expected));
    }

    std::cout << "All tests passed!" << std::endl;
}
