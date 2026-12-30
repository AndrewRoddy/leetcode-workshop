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

    std::cout << "All tests passed!" << std::endl;
}
