#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// countNegatives needs variables to reference, so this lets us pass values directly
int run(std::vector<std::vector<int>> grid) {
    Solution test;
    return test.countNegatives(grid);
}

int main() {
    assert(run({{4, 3, 2, -1}, {3, 2, 1, -1}, {1, 1, -1, -2}, {-1, -1, -2, -3}}) == 8);
    assert(run({{3, 2}, {1, 0}}) == 0);

    assert(run({{-1}}) == 1);
    assert(run({{0}}) == 0);
    assert(run({{5, 1, 0, -5}}) == 1); // One row
    assert(run({{2}, {-1}, {-1}}) == 2); // One column
    assert(run({{-1, -2}, {-3, -4}}) == 4);

    std::cout << "All tests passed!" << std::endl;
}
