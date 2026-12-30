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

    std::cout << "All tests passed!" << std::endl;
}
