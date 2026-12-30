#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// maxSumAfterPartitioning needs variables to reference, so this lets us pass values directly
int run(std::vector<int> arr, int k) {
    Solution test;
    return test.maxSumAfterPartitioning(arr, k);
}

int main() {
    assert(run({1, 15, 7, 9, 2, 5, 10}, 3) == 84);
    assert(run({1, 4, 1, 5, 7, 3, 6, 1, 9, 9, 3}, 4) == 83);
    assert(run({1}, 1) == 1);

    assert(run({3, 1, 2}, 1) == 6); // Nothing can change
    assert(run({1, 2, 9}, 3) == 27); // One section
    assert(run({0, 0}, 2) == 0);

    std::cout << "All tests passed!" << std::endl;
}
