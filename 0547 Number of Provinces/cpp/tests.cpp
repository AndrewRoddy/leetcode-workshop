#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// findCircleNum needs variables to reference, so this lets us pass values directly
int run(std::vector<std::vector<int>> isConnected) {
    Solution test;
    return test.findCircleNum(isConnected);
}

int main() {
    assert(run({{1, 1, 0}, {1, 1, 0}, {0, 0, 1}}) == 2);
    assert(run({{1, 0, 0}, {0, 1, 0}, {0, 0, 1}}) == 3);

    assert(run({{1}}) == 1);
    assert(run({{1, 0, 0, 1}, {0, 1, 1, 0}, {0, 1, 1, 1}, {1, 0, 1, 1}}) == 1); // 0 reaches 1 through 3 and 2
    assert(run({{1, 1}, {1, 1}}) == 1);

    assert(run({{1, 0, 1}, {0, 1, 0}, {1, 0, 1}}) == 2);
    assert(run({{1, 1, 0, 0}, {1, 1, 0, 0}, {0, 0, 1, 1}, {0, 0, 1, 1}}) == 2);

    { // Biggest
        // 200 cities, the most LeetCode allows. None are connected
        std::vector<std::vector<int>> isConnected(200, std::vector<int>(200));
        for (int row = 0; row < 200; ++row) {
            for (int column = 0; column < 200; ++column) isConnected[row][column] = row == column ? 1 : 0;
        }
        assert(run(isConnected) == 200);
    }

    { // Biggest line
        // Each city is only connected to the ones next to it
        std::vector<std::vector<int>> isConnected(200, std::vector<int>(200));
        for (int row = 0; row < 200; ++row) {
            for (int column = 0; column < 200; ++column) isConnected[row][column] = row - column < 2 && column - row < 2 ? 1 : 0;
        }
        assert(run(isConnected) == 1);
    }

    std::cout << "All tests passed!" << std::endl;
}
