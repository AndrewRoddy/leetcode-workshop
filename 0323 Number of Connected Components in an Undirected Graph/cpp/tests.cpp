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

    std::cout << "All tests passed!" << std::endl;
}
