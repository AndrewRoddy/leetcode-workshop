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

    std::cout << "All tests passed!" << std::endl;
}
