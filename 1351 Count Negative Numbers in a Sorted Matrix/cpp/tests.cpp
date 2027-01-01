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

    // 100 by 100, the most LeetCode allows. Row 0 has no negatives, row 1 has one, and so on
    std::vector<std::vector<int>> grid(100, std::vector<int>(100));
    for (int row = 0; row < 100; ++row) {
        for (int column = 0; column < 100; ++column) grid[row][column] = 99 - row - column;
    }
    assert(run(grid) == 4950);
    assert(run(std::vector<std::vector<int>>(100, std::vector<int>(100, -100))) == 10000);

    std::cout << "All tests passed!" << std::endl;
}
