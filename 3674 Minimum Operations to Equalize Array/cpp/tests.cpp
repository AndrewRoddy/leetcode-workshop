#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// minOperations needs a variable to reference, so this lets us pass {1, 2} directly
int run(std::vector<int> nums) {
    Solution test;
    return test.minOperations(nums);
}

int main() {
    assert(run({1, 2}) == 1);
    assert(run({5, 5, 5}) == 0);
    assert(run({7}) == 0);
    assert(run({1, 2, 1}) == 1); // First and last match, middle doesn't
    assert(run({4, 4, 4, 5}) == 1);
    assert(run({1, 2, 3}) == 1); // One operation is enough, however many are different
    assert(run({1, 2, 2}) == 1);

    // 100 numbers, the most LeetCode allows
    std::vector<int> different;
    for (int i = 1; i <= 100; ++i) different.push_back(i);
    assert(run(different) == 1);
    assert(run(std::vector<int>(100, 100000)) == 0);

    std::cout << "All tests passed!" << std::endl;
}
