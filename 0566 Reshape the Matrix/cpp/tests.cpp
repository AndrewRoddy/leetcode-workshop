#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// matrixReshape needs variables to reference, so this lets us pass values directly
std::vector<std::vector<int>> run(std::vector<std::vector<int>> mat, int r, int c) {
    Solution test;
    return test.matrixReshape(mat, r, c);
}

int main() {
    assert((run({{1, 2}, {3, 4}}, 1, 4) == std::vector<std::vector<int>>{{1, 2, 3, 4}}));
    assert((run({{1, 2}, {3, 4}}, 2, 4) == std::vector<std::vector<int>>{{1, 2}, {3, 4}}));

    assert((run({{1, 2}, {3, 4}}, 4, 1) == std::vector<std::vector<int>>{{1}, {2}, {3}, {4}}));
    assert((run({{1, 2, 3}, {4, 5, 6}}, 3, 2) == std::vector<std::vector<int>>{{1, 2}, {3, 4}, {5, 6}}));
    assert((run({{7}}, 1, 1) == std::vector<std::vector<int>>{{7}}));
    assert((run({{1, 2, 3}}, 1, 2) == std::vector<std::vector<int>>{{1, 2, 3}})); // Too many numbers

    assert((run({{1, 2}, {3, 4}}, 3, 1) == std::vector<std::vector<int>>{{1, 2}, {3, 4}})); // Too few spots
    assert((run({{1, 2}, {3, 4}, {5, 6}}, 2, 3) == std::vector<std::vector<int>>{{1, 2, 3}, {4, 5, 6}}));

    { // Biggest
        // 100 by 100, the most LeetCode allows
        std::vector<std::vector<int>> mat(100, std::vector<int>(100));
        for (int row = 0; row < 100; ++row) {
            for (int column = 0; column < 100; ++column) mat[row][column] = (row * 100 + column) % 1000;
        }
        std::vector<std::vector<int>> expected(50, std::vector<int>(200));
        for (int row = 0; row < 50; ++row) {
            for (int column = 0; column < 200; ++column) expected[row][column] = (row * 200 + column) % 1000;
        }
        assert((run(mat, 50, 200) == expected));
    }

    std::cout << "All tests passed!" << std::endl;
}
