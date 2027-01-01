#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// maxProfit needs variables to reference, so this lets us pass values directly
int run(std::vector<int> prices) {
    Solution test;
    return test.maxProfit(prices);
}

int main() {
    assert(run({7, 1, 5, 3, 6, 4}) == 7);
    assert(run({1, 2, 3, 4, 5}) == 4);
    assert(run({7, 6, 4, 3, 1}) == 0);

    assert(run({5}) == 0);
    assert(run({3, 3, 3}) == 0);
    assert(run({1, 9, 1, 9}) == 16);

    assert(run({2, 1, 2, 0, 1}) == 2);
    assert(run({3, 3, 5, 0, 0, 3, 1, 4}) == 8);
    assert(run({1, 5, 2, 8}) == 10); // Selling in between makes more

    { // Biggest
        // 30,000 prices, the most LeetCode allows
        std::vector<int> prices;
        for (int i = 0; i < 30000; ++i) prices.push_back(i % 2 == 0 ? 0 : 10000);
        assert(run(prices) == 150000000);
    }

    { // Biggest climbing
        // Goes up by 1 every three days
        std::vector<int> prices;
        for (int i = 0; i < 30000; ++i) prices.push_back(i / 3);
        assert(run(prices) == 9999);
    }

    std::cout << "All tests passed!" << std::endl;
}
