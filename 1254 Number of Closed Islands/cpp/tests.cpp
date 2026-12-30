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

    std::cout << "All tests passed!" << std::endl;
}
