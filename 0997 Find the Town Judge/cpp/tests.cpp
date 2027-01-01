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

    assert(run(4, {{1, 2}, {3, 2}}) == -1); // 4 doesn't trust anyone, but 4 isn't trusted either
    assert(run(3, {{1, 2}, {3, 2}, {2, 1}}) == -1); // Everyone trusts 2, but 2 trusts 1

    { // Biggest
        // 1000 people, the most LeetCode allows. Everyone trusts the last one
        std::vector<std::vector<int>> trust;
        for (int i = 0; i < 999; ++i) trust.push_back({i + 1, 1000});
        assert(run(1000, trust) == 1000);
    }

    std::cout << "All tests passed!" << std::endl;
}
