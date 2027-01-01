#include <cassert>
#include <iostream>
#include <vector>
#include "main.cpp"

// The answer can be in any order, so check the indexes instead of comparing exactly
bool isValid(std::vector<int> nums, int target) {
    Solution test;
    std::vector<int> out = test.twoSum(nums, target);
    return out.size() == 2 && out[0] != out[1] && nums.at(out[0]) + nums.at(out[1]) == target;
}

int main() {
    assert(isValid({2, 7, 11, 15}, 9));
    assert(isValid({3, 2, 4}, 6)); // Can't use the 3 twice
    assert(isValid({3, 3}, 6));
    assert(isValid({-1, -2, -3, -4, -5}, -8));
    assert(isValid({0, 4, 3, 0}, 0));

    assert(isValid({1000000000, 3, -1000000000, 5}, 0));
    assert(isValid({5, 1, 2, 5}, 10)); // The same number at both ends

    { // Biggest
        // 10,000 numbers, the most LeetCode allows. Only the last two work
        std::vector<int> nums;
        for (int i = 0; i < 10000; ++i) nums.push_back(i * 2);
        assert(isValid(nums, 39994));
    }

    std::cout << "All tests passed!" << std::endl;
}
