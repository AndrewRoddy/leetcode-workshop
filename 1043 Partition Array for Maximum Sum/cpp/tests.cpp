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

    assert(run({10, 9, 3, 2}, 2) == 30); // Two groups of two
    assert(run({9, 1, 1, 9}, 3) == 36); // The big ones go at the ends of different groups

    { // Biggest
        // 500 numbers, the most LeetCode allows. Too slow without saving earlier answers
        std::vector<int> arr;
        for (int i = 0; i < 500; ++i) arr.push_back(1000);
        assert(run(arr, 10) == 500000);
    }

    { // One section
        // Everything becomes the last number
        std::vector<int> arr;
        for (int i = 0; i < 500; ++i) arr.push_back(i + 1);
        assert(run(arr, 500) == 250000);
    }

    std::cout << "All tests passed!" << std::endl;
}
