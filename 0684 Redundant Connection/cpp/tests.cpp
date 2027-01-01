#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// findRedundantConnection needs variables to reference, so this lets us pass values directly
std::vector<int> run(std::vector<std::vector<int>> edges) {
    Solution test;
    return test.findRedundantConnection(edges);
}

int main() {
    assert((run({{1, 2}, {1, 3}, {2, 3}}) == std::vector<int>{2, 3}));
    assert((run({{1, 2}, {2, 3}, {3, 4}, {1, 4}, {1, 5}}) == std::vector<int>{1, 4}));

    assert((run({{3, 4}, {1, 2}, {2, 4}, {3, 5}, {2, 5}}) == std::vector<int>{2, 5}));
    assert((run({{2, 3}, {1, 2}, {1, 3}, {3, 4}, {4, 5}}) == std::vector<int>{1, 3})); // The loop isn't at the end

    assert((run({{1, 2}, {1, 3}, {1, 4}, {3, 4}, {4, 5}}) == std::vector<int>{3, 4}));
    assert((run({{1, 4}, {3, 4}, {1, 3}, {1, 2}, {4, 5}}) == std::vector<int>{1, 3}));
    assert((run({{2, 3}, {2, 5}, {1, 5}, {2, 4}, {1, 4}}) == std::vector<int>{1, 4}));

    { // Biggest
        // 1000 nodes in one big loop, the most LeetCode allows
        std::vector<std::vector<int>> edges;
        for (int i = 0; i < 1000; ++i) edges.push_back({i < 999 ? i + 1 : 1, i < 999 ? i + 2 : 1000});
        assert((run(edges) == std::vector<int>{1, 1000}));
    }

    std::cout << "All tests passed!" << std::endl;
}
