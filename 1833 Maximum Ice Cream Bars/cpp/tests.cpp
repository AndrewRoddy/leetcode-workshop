#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// maxIceCream needs variables to reference, so this lets us pass values directly
int run(std::vector<int> costs, int coins) {
    Solution test;
    return test.maxIceCream(costs, coins);
}

int main() {
    assert(run({1, 3, 2, 4, 1}, 7) == 4);
    assert(run({10, 6, 8, 7, 7, 8}, 5) == 0);
    assert(run({1, 6, 3, 1, 2, 5}, 20) == 6);

    assert(run({5}, 5) == 1);
    assert(run({5, 1}, 5) == 1);
    assert(run({100000, 100000, 100000}, 250000) == 2);

    assert(run({3, 3, 3}, 8) == 2);
    assert(run({1, 1, 1, 1}, 10) == 4); // Coins left over

    { // Biggest
        // 100,000 bars, the most LeetCode allows, from most to least expensive
        // 1 + 2 + ... + 14141 is exactly 99991011
        std::vector<int> costs;
        for (int i = 0; i < 100000; ++i) costs.push_back(100000 - i);
        assert(run(costs, 99991011) == 14141);
    }

    { // One coin short
        std::vector<int> costs;
        for (int i = 0; i < 100000; ++i) costs.push_back(100000 - i);
        assert(run(costs, 99991010) == 14140);
    }

    std::cout << "All tests passed!" << std::endl;
}
