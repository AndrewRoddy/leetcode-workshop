#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// kthSmallest needs variables to reference, so this lets us pass values directly
int run(std::vector<std::vector<int>> matrix, int k) {
    Solution test;
    return test.kthSmallest(matrix, k);
}

int main() {
    assert(run({{1, 5, 9}, {10, 11, 13}, {12, 13, 15}}, 8) == 13);
    assert(run({{-5}}, 1) == -5);

    assert(run({{1, 2}, {1, 3}}, 2) == 1); // A repeat
    assert(run({{1, 2}, {1, 3}}, 4) == 3); // The largest
    assert(run({{-9, -4, 0}, {-7, 2, 5}, {1, 3, 8}}, 5) == 1);

    assert(run({{1, 3, 5}, {6, 7, 12}, {11, 14, 14}}, 6) == 11);
    assert(run({{1, 2, 3}, {4, 5, 6}, {7, 8, 9}}, 5) == 5);
    assert(run({{-1000000000, 0}, {0, 1000000000}}, 4) == 1000000000);

    { // Biggest
        // 300 by 300, the most LeetCode allows. The 299 is on the diagonal, right in the middle
        std::vector<std::vector<int>> matrix(300, std::vector<int>(300));
        for (int row = 0; row < 300; ++row) {
            for (int column = 0; column < 300; ++column) matrix[row][column] = row + column;
        }
        assert(run(matrix, 45000) == 299);
    }

    { // Biggest last
        std::vector<std::vector<int>> matrix(300, std::vector<int>(300));
        for (int row = 0; row < 300; ++row) {
            for (int column = 0; column < 300; ++column) matrix[row][column] = row + column;
        }
        assert(run(matrix, 90000) == 598);
    }

    std::cout << "All tests passed!" << std::endl;
}
