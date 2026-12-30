#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// kthSmallest needs variables to reference, so this lets us pass values directly
int run(std::vector<std::vector<int>> matrix, int k) {
    Solution test;
    return test.kthSmallest(matrix, k);
}

int main() {
    assert(run({{1, 5, 9}, {10, 11, 13}, {12, 13, 15}}, 8) == 13);
    assert(run({{-5}}, 1) == -5);

    assert(run({{1, 2}, {1, 3}}, 2) == 1); // A repeat
    assert(run({{1, 2}, {1, 3}}, 4) == 3); // The largest
    assert(run({{-9, -4, 0}, {-7, 2, 5}, {1, 3, 8}}, 5) == 1);

    std::cout << "All tests passed!" << std::endl;
}
