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

    std::cout << "All tests passed!" << std::endl;
}
