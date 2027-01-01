#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// makeConnected needs variables to reference, so this lets us pass values directly
int run(int n, std::vector<std::vector<int>> connections) {
    Solution test;
    return test.makeConnected(n, connections);
}

int main() {
    assert(run(4, {{0, 1}, {0, 2}, {1, 2}}) == 1);
    assert(run(6, {{0, 1}, {0, 2}, {0, 3}, {1, 2}, {1, 3}}) == 2);
    assert(run(6, {{0, 1}, {0, 2}, {0, 3}, {1, 2}}) == -1);

    assert(run(2, {{0, 1}}) == 0); // Already connected
    assert(run(5, {{0, 1}, {0, 2}, {3, 4}, {2, 3}}) == 0);
    assert(run(3, {{0, 1}}) == -1);

    assert(run(6, {{0, 1}, {0, 2}, {3, 4}, {3, 5}, {4, 5}}) == 1); // The spare cable is in the second group
    assert(run(5, {{0, 1}, {0, 2}, {1, 2}}) == -1); // One short
    assert(run(4, {{2, 3}, {1, 2}, {1, 3}}) == 1); // 0 has no cables

    { // Biggest
        // 100,000 computers, the most LeetCode allows. All but the last are connected to the first
        // There are no spare cables
        std::vector<std::vector<int>> connections;
        for (int i = 0; i < 99998; ++i) connections.push_back({0, i + 1});
        assert(run(100000, connections) == -1);
    }

    { // Biggest connected
        std::vector<std::vector<int>> connections;
        for (int i = 0; i < 99999; ++i) connections.push_back({0, i + 1});
        assert(run(100000, connections) == 0);
    }

    std::cout << "All tests passed!" << std::endl;
}
