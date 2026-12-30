#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// reconstructQueue needs variables to reference, so this lets us pass values directly
std::vector<std::vector<int>> run(std::vector<std::vector<int>> people) {
    Solution test;
    return test.reconstructQueue(people);
}

int main() {
    assert((run({{7, 0}, {4, 4}, {7, 1}, {5, 0}, {6, 1}, {5, 2}}) == std::vector<std::vector<int>>{{5, 0}, {7, 0}, {5, 2}, {6, 1}, {4, 4}, {7, 1}}));
    assert((run({{6, 0}, {5, 0}, {4, 0}, {3, 2}, {2, 2}, {1, 4}}) == std::vector<std::vector<int>>{{4, 0}, {5, 0}, {2, 2}, {3, 2}, {1, 4}, {6, 0}}));

    assert((run({{3, 0}}) == std::vector<std::vector<int>>{{3, 0}}));
    assert((run({{5, 1}, {5, 2}, {5, 0}}) == std::vector<std::vector<int>>{{5, 0}, {5, 1}, {5, 2}})); // All the same height
    assert((run({{1, 0}, {2, 0}}) == std::vector<std::vector<int>>{{1, 0}, {2, 0}}));

    std::cout << "All tests passed!" << std::endl;
}
