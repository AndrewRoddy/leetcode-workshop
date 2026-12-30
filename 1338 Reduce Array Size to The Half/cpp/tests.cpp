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

    std::cout << "All tests passed!" << std::endl;
}
