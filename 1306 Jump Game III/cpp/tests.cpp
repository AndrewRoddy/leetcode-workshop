#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// canReach needs variables to reference, so this lets us pass values directly
bool run(std::vector<int> arr, int start) {
    Solution test;
    return test.canReach(arr, start);
}

int main() {
    assert(run({4, 2, 3, 0, 3, 1, 2}, 5) == true);
    assert(run({4, 2, 3, 0, 3, 1, 2}, 0) == true);
    assert(run({3, 0, 2, 1, 2}, 2) == false);

    assert(run({0}, 0) == true);
    assert(run({1, 1, 1, 1}, 0) == false); // No zeros
    assert(run({2, 1, 1, 0}, 0) == true);

    std::cout << "All tests passed!" << std::endl;
}
