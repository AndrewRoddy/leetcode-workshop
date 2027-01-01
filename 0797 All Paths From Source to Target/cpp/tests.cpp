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

// allPathsSourceTarget needs variables to reference, so this lets us pass values directly
std::vector<std::vector<int>> run(std::vector<std::vector<int>> graph) {
    Solution test;
    return test.allPathsSourceTarget(graph);
}

int main() {
    assert((sorted(run({{1, 2}, {3}, {3}, {}})) == sorted(std::vector<std::vector<int>>{{0, 1, 3}, {0, 2, 3}})));
    assert((sorted(run({{4, 3, 1}, {3, 2, 4}, {3}, {4}, {}})) == sorted(std::vector<std::vector<int>>{{0, 4}, {0, 3, 4}, {0, 1, 3, 4}, {0, 1, 2, 3, 4}, {0, 1, 4}})));

    assert((sorted(run({{1}, {}})) == sorted(std::vector<std::vector<int>>{{0, 1}})));
    assert((sorted(run({{1}, {}, {}})) == sorted(std::vector<std::vector<int>>{}))); // Can't reach the end
    assert((sorted(run({{1, 2, 3}, {2}, {3}, {}})) == sorted(std::vector<std::vector<int>>{{0, 1, 2, 3}, {0, 2, 3}, {0, 3}})));

    assert((sorted(run({{2}, {}, {1}})) == sorted(std::vector<std::vector<int>>{{0, 2}}))); // The path ends at 2, even though 2 leads to 1
    assert((sorted(run({{2}, {2}, {}})) == sorted(std::vector<std::vector<int>>{{0, 2}})));
    assert((sorted(run({{1, 2}, {3}, {3}, {4}, {}})) == sorted(std::vector<std::vector<int>>{{0, 1, 3, 4}, {0, 2, 3, 4}})));

    std::cout << "All tests passed!" << std::endl;
}
