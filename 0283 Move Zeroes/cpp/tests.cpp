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

    std::cout << "All tests passed!" << std::endl;
}
