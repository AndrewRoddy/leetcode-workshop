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

    std::cout << "All tests passed!" << std::endl;
}
