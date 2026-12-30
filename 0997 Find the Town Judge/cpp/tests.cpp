#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// findJudge needs variables to reference, so this lets us pass values directly
int run(int n, std::vector<std::vector<int>> trust) {
    Solution test;
    return test.findJudge(n, trust);
}

int main() {
    assert(run(2, {{1, 2}}) == 2);
    assert(run(3, {{1, 3}, {2, 3}}) == 3);
    assert(run(3, {{1, 3}, {2, 3}, {3, 1}}) == -1);

    assert(run(1, {}) == 1); // Nobody else has to trust them
    assert(run(2, {}) == -1);
    assert(run(3, {{1, 2}, {2, 3}}) == -1);
    assert(run(4, {{1, 3}, {1, 4}, {2, 3}, {2, 4}, {4, 3}}) == 3);

    std::cout << "All tests passed!" << std::endl;
}
