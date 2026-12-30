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

    std::cout << "All tests passed!" << std::endl;
}
