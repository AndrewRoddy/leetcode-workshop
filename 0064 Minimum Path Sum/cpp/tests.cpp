#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// minPathSum needs variables to reference, so this lets us pass values directly
int run(std::vector<std::vector<int>> grid) {
    Solution test;
    return test.minPathSum(grid);
}

int main() {
    assert(run({{1, 3, 1}, {1, 5, 1}, {4, 2, 1}}) == 7);
    assert(run({{1, 2, 3}, {4, 5, 6}}) == 12);

    assert(run({{5}}) == 5);
    assert(run({{1, 2, 3}}) == 6); // One row
    assert(run({{1}, {2}, {3}}) == 6); // One column
    assert(run({{1, 1, 9}, {9, 1, 9}, {9, 1, 1}}) == 5);

    assert(run({{1, 2, 1}, {1, 9, 1}, {1, 9, 1}}) == 6); // Down looks better at first
    assert(run({{0, 0}, {0, 0}}) == 0);
    assert(run({{1, 2}, {1, 1}}) == 3);

    { // Biggest
        // 200 by 200, the most LeetCode allows. Too slow without saving earlier answers
        std::vector<std::vector<int>> grid(200, std::vector<int>(200, 1));
        assert(run(grid) == 399);
    }

    std::cout << "All tests passed!" << std::endl;
}
