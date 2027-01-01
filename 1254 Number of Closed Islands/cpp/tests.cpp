#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// closedIsland needs variables to reference, so this lets us pass values directly
int run(std::vector<std::vector<int>> grid) {
    Solution test;
    return test.closedIsland(grid);
}

int main() {
    assert(run({{0, 0, 1, 0, 0}, {0, 1, 0, 1, 0}, {0, 1, 1, 1, 0}}) == 1);
    assert(run({{1, 1, 1, 1, 1, 1, 1}, {1, 0, 0, 0, 0, 0, 1}, {1, 0, 1, 1, 1, 0, 1}, {1, 0, 1, 0, 1, 0, 1}, {1, 0, 1, 1, 1, 0, 1}, {1, 0, 0, 0, 0, 0, 1}, {1, 1, 1, 1, 1, 1, 1}}) == 2);

    assert(run({{1, 1, 1, 1, 1, 1, 1, 0}, {1, 0, 0, 0, 0, 1, 1, 0}, {1, 0, 1, 0, 1, 1, 1, 0}, {1, 0, 0, 0, 0, 1, 0, 1}, {1, 1, 1, 1, 1, 1, 1, 0}}) == 2);

    assert(run({{0}}) == 0); // On the edge
    assert(run({{1, 1, 1}, {1, 0, 1}, {1, 1, 1}}) == 1);
    assert(run({{1, 1, 1}, {1, 0, 0}, {1, 1, 1}}) == 0);

    assert(run({{1, 1, 1, 1}, {1, 0, 1, 1}, {1, 1, 0, 1}, {1, 1, 1, 1}}) == 2); // Corners don't count
    assert(run({{1, 1, 1}, {1, 1, 1}}) == 0);
    assert(run({{1, 1, 1, 1}, {1, 0, 0, 1}, {1, 1, 0, 1}, {1, 1, 0, 1}}) == 0); // Reaches the edge further down

    { // Biggest
        // 100 by 100, the most LeetCode allows. A checkerboard, where the ones on the edge don't count
        std::vector<std::vector<int>> grid(100, std::vector<int>(100));
        for (int row = 0; row < 100; ++row) {
            for (int column = 0; column < 100; ++column) grid[row][column] = (row + column) % 2;
        }
        assert(run(grid) == 4802);
    }

    std::cout << "All tests passed!" << std::endl;
}
