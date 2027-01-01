#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// minSetSize needs variables to reference, so this lets us pass values directly
int run(std::vector<int> arr) {
    Solution test;
    return test.minSetSize(arr);
}

int main() {
    assert(run({3, 3, 3, 3, 5, 5, 5, 2, 2, 7}) == 2);
    assert(run({7, 7, 7, 7, 7, 7}) == 1);

    assert(run({1, 9}) == 1);
    assert(run({1, 2, 3, 4, 5, 6}) == 3); // All different
    assert(run({1, 1, 2, 3}) == 1); // Exactly half

    assert(run({1, 1, 2, 2, 3, 3, 4, 4, 5, 6}) == 3);
    assert(run({9, 77, 63, 22, 92, 9, 14, 54, 8, 38, 18, 19, 38, 68, 58, 19}) == 5);
    assert(run({1, 2, 2, 2}) == 1); // The most common isn't first

    { // Biggest
        // 100,000 numbers, the most LeetCode allows. All different
        std::vector<int> arr;
        for (int i = 0; i < 100000; ++i) arr.push_back(i + 1);
        assert(run(arr) == 50000);
    }

    { // Biggest pairs
        std::vector<int> arr;
        for (int i = 0; i < 100000; ++i) arr.push_back(i / 2 + 1);
        assert(run(arr) == 25000);
    }

    std::cout << "All tests passed!" << std::endl;
}
