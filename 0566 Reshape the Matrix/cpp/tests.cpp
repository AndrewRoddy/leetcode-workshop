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

    std::cout << "All tests passed!" << std::endl;
}
