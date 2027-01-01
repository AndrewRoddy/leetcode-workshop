#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// nextGreaterElements needs variables to reference, so this lets us pass values directly
std::vector<int> run(std::vector<int> nums) {
    Solution test;
    return test.nextGreaterElements(nums);
}

int main() {
    assert((run({1, 2, 1}) == std::vector<int>{2, -1, 2}));
    assert((run({1, 2, 3, 4, 3}) == std::vector<int>{2, 3, 4, -1, 4}));

    assert((run({5}) == std::vector<int>{-1}));
    assert((run({3, 3, 3}) == std::vector<int>{-1, -1, -1}));
    assert((run({5, 4, 3, 2, 1}) == std::vector<int>{-1, 5, 5, 5, 5}));
    assert((run({-2, -1}) == std::vector<int>{-1, -1})); // The first answer really is the number -1

    assert((run({1, 2, 3, 2, 1}) == std::vector<int>{2, 3, -1, 3, 2}));
    assert((run({3, 8, 4, 1, 2}) == std::vector<int>{8, -1, 8, 2, 3})); // The 2 wraps around to the 3
    assert((run({1000000000, -1000000000}) == std::vector<int>{-1, 1000000000}));

    { // Biggest
        // 10,000 numbers, the most LeetCode allows. All but the first wrap around
        std::vector<int> nums;
        for (int i = 0; i < 10000; ++i) nums.push_back(10000 - i);
        std::vector<int> expected;
        for (int i = 0; i < 10000; ++i) expected.push_back(i == 0 ? -1 : 10000);
        assert((run(nums) == expected));
    }

    std::cout << "All tests passed!" << std::endl;
}
