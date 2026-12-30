#include <algorithm>
#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// The answer can be in any order, so sort before comparing
template <typename T>
std::vector<T> sorted(std::vector<T> items) {
    std::sort(items.begin(), items.end());
    return items;
}

// kClosest needs variables to reference, so this lets us pass values directly
std::vector<std::vector<int>> run(std::vector<std::vector<int>> points, int k) {
    Solution test;
    return test.kClosest(points, k);
}

int main() {
    assert((sorted(run({{1, 3}, {-2, 2}}, 1)) == sorted(std::vector<std::vector<int>>{{-2, 2}})));
    assert((sorted(run({{3, 3}, {5, -1}, {-2, 4}}, 2)) == sorted(std::vector<std::vector<int>>{{3, 3}, {-2, 4}})));

    assert((sorted(run({{0, 0}}, 1)) == sorted(std::vector<std::vector<int>>{{0, 0}})));
    assert((sorted(run({{1, 1}, {2, 2}}, 2)) == sorted(std::vector<std::vector<int>>{{1, 1}, {2, 2}}))); // All of them
    assert((sorted(run({{-10, 0}, {0, 1}, {5, 5}}, 1)) == sorted(std::vector<std::vector<int>>{{0, 1}})));

    std::cout << "All tests passed!" << std::endl;
}
