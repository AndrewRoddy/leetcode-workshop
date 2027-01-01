#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// countComponents needs variables to reference, so this lets us pass values directly
int run(int n, std::vector<std::vector<int>> edges) {
    Solution test;
    return test.countComponents(n, edges);
}

int main() {
    assert(run(5, {{0, 1}, {1, 2}, {3, 4}}) == 2);
    assert(run(5, {{0, 1}, {1, 2}, {2, 3}, {3, 4}}) == 1);

    assert(run(4, {{2, 3}}) == 3);
    assert(run(3, {{0, 1}, {0, 2}, {1, 2}}) == 1); // A loop
    assert(run(4, {{0, 1}, {2, 3}, {1, 2}}) == 1); // The last edge joins two groups

    assert(run(6, {{0, 1}, {2, 3}, {4, 5}}) == 3);
    assert(run(5, {{0, 4}, {1, 2}, {2, 4}}) == 2); // 3 is on its own

    { // Biggest
        // 2000 nodes, the most LeetCode allows, in pairs
        std::vector<std::vector<int>> edges;
        for (int i = 0; i < 1000; ++i) edges.push_back({i * 2, i * 2 + 1});
        assert(run(2000, edges) == 1000);
    }

    { // Long line
        std::vector<std::vector<int>> edges;
        for (int i = 0; i < 999; ++i) edges.push_back({i, i + 1});
        assert(run(1000, edges) == 1);
    }

    std::cout << "All tests passed!" << std::endl;
}
