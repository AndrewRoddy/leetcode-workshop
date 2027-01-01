#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// eventualSafeNodes needs variables to reference, so this lets us pass values directly
std::vector<int> run(std::vector<std::vector<int>> graph) {
    Solution test;
    return test.eventualSafeNodes(graph);
}

int main() {
    assert((run({{1, 2}, {2, 3}, {5}, {0}, {5}, {}, {}}) == std::vector<int>{2, 4, 5, 6}));
    assert((run({{1, 2, 3, 4}, {1, 2}, {3, 4}, {0, 4}, {}}) == std::vector<int>{4}));

    assert((run({{}}) == std::vector<int>{0}));
    assert((run({{0}}) == std::vector<int>{})); // Leads to itself
    assert((run({{1}, {2}, {}}) == std::vector<int>{0, 1, 2}));
    assert((run({{1}, {0}, {0}}) == std::vector<int>{})); // 2 leads into a loop

    assert((run({{1}, {1}, {}}) == std::vector<int>{2}));
    assert((run({{}, {0, 2, 3, 4}, {3}, {4}, {}}) == std::vector<int>{0, 1, 2, 3, 4}));
    assert((run({{1, 2}, {}, {0}}) == std::vector<int>{1})); // One safe way out isn't enough

    { // Biggest
        // 10,000 nodes, the most LeetCode allows. They form loops of 100
        std::vector<std::vector<int>> graph;
        for (int i = 0; i < 10000; ++i) graph.push_back({i % 100 == 99 ? i - 99 : i + 1});
        assert((run(graph) == std::vector<int>{}));
    }

    { // Self loop
        // Only the last node leads to itself, and everyone else leads to it
        std::vector<std::vector<int>> graph;
        for (int i = 0; i < 1000; ++i) graph.push_back({i < 999 ? i + 1 : 999});
        assert((run(graph) == std::vector<int>{}));
    }

    std::cout << "All tests passed!" << std::endl;
}
