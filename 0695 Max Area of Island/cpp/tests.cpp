#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// maxAreaOfIsland needs variables to reference, so this lets us pass values directly
int run(std::vector<std::vector<int>> grid) {
    Solution test;
    return test.maxAreaOfIsland(grid);
}

int main() {
    assert(run({{1, 1, 0}, {0, 1, 0}, {0, 0, 1}}) == 3);
    assert(run({{0, 0, 0, 0, 0, 0, 0, 0}}) == 0);

    assert(run({{0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0}, {0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0}, {0, 1, 1, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0}, {0, 1, 0, 0, 1, 1, 0, 0, 1, 0, 1, 0, 0}, {0, 1, 0, 0, 1, 1, 0, 0, 1, 1, 1, 0, 0}, {0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0}, {0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0}, {0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0}}) == 6);

    assert(run({{1}}) == 1);
    assert(run({{1, 1}, {1, 1}}) == 4);
    assert(run({{1, 1, 1}, {1, 0, 1}, {1, 1, 1}}) == 8); // A ring

    assert(run({{1, 0}, {0, 1}}) == 1); // Corners don't count
    assert(run({{1, 1, 0, 1, 1, 1}}) == 3); // The biggest isn't first
    assert(run({{1, 0, 1}, {1, 1, 1}}) == 5);

    { // Biggest
        // 50 by 50, the most LeetCode allows. All one island
        std::vector<std::vector<int>> grid(50, std::vector<int>(50, 1));
        assert(run(grid) == 2500);
    }

    { // Checkerboard
        // No island is bigger than one square
        std::vector<std::vector<int>> grid(50, std::vector<int>(50));
        for (int row = 0; row < 50; ++row) {
            for (int column = 0; column < 50; ++column) grid[row][column] = (row + column) % 2;
        }
        assert(run(grid) == 1);
    }

    std::cout << "All tests passed!" << std::endl;
}
