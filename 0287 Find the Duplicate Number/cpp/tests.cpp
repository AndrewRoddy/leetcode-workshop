#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// findDuplicate needs variables to reference, so this lets us pass values directly
int run(std::vector<int> nums) {
    Solution test;
    return test.findDuplicate(nums);
}

int main() {
    assert(run({1, 3, 4, 2, 2}) == 2);
    assert(run({3, 1, 3, 4, 2}) == 3);
    assert(run({3, 3, 3, 3, 3}) == 3);

    assert(run({1, 1}) == 1);
    assert(run({2, 5, 9, 6, 9, 3, 8, 9, 7, 1}) == 9);
    assert(run({4, 1, 2, 4, 3}) == 4); // At both ends

    assert(run({2, 2, 2, 2, 2}) == 2);
    assert(run({1, 2, 3, 4, 4}) == 4);
    assert(run({1, 4, 4, 2, 4}) == 4); // 3 is missing

    { // Biggest
        // 100,001 numbers, the most LeetCode allows. Only the last one is a repeat
        // Comparing every pair takes billions of steps
        std::vector<int> nums;
        for (int i = 0; i < 100001; ++i) nums.push_back(i < 100000 ? i + 1 : 77777);
        assert(run(nums) == 77777);
    }

    std::cout << "All tests passed!" << std::endl;
}
