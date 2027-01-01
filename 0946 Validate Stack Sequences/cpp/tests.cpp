#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// validateStackSequences needs variables to reference, so this lets us pass values directly
bool run(std::vector<int> pushed, std::vector<int> popped) {
    Solution test;
    return test.validateStackSequences(pushed, popped);
}

int main() {
    assert(run({1, 2, 3, 4, 5}, {4, 5, 3, 2, 1}) == true);
    assert(run({1, 2, 3, 4, 5}, {4, 3, 5, 1, 2}) == false);

    assert(run({0}, {0}) == true);
    assert(run({1, 2, 3}, {1, 2, 3}) == true); // Pop right after each push
    assert(run({1, 2, 3}, {3, 1, 2}) == false);

    assert(run({1, 2}, {2, 1}) == true);
    assert(run({1, 2, 3, 4}, {2, 4, 3, 1}) == true);
    assert(run({1, 2, 3, 4}, {4, 1, 2, 3}) == false);
    assert(run({2, 1, 0}, {1, 2, 0}) == true);

    { // Biggest
        // 1000 numbers, the most LeetCode allows, popped in the opposite order
        std::vector<int> pushed;
        for (int i = 0; i < 1000; ++i) pushed.push_back(i);
        std::vector<int> popped;
        for (int i = 0; i < 1000; ++i) popped.push_back(999 - i);
        assert(run(pushed, popped) == true);
    }

    { // Biggest wrong order
        // After popping the 999, the 998 has to come before the 0
        std::vector<int> pushed;
        for (int i = 0; i < 1000; ++i) pushed.push_back(i);
        std::vector<int> popped;
        for (int i = 0; i < 1000; ++i) popped.push_back(i == 0 ? 999 : i - 1);
        assert(run(pushed, popped) == false);
    }

    std::cout << "All tests passed!" << std::endl;
}
