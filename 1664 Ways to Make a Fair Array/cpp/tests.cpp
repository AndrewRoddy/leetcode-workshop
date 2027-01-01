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

    assert(run({1, 1}) == 0);
    assert(run({2, 2, 2, 2, 2}) == 5);
    assert(run({1, 2, 1, 2, 1}) == 1);
    assert(run({6, 1, 7, 4, 1}) == 0);

    { // Biggest
        // Almost 100,000 numbers, the most LeetCode allows. Any one of them can go
        // Adding everything up again for each one takes billions of steps
        std::vector<int> nums;
        for (int i = 0; i < 99999; ++i) nums.push_back(5);
        assert(run(nums) == 99999);
    }

    std::cout << "All tests passed!" << std::endl;
}
