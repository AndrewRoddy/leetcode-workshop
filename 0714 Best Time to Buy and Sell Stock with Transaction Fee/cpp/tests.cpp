#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// maxProfit needs variables to reference, so this lets us pass values directly
int run(std::vector<int> prices, int fee) {
    Solution test;
    return test.maxProfit(prices, fee);
}

int main() {
    assert(run({1, 3, 2, 8, 4, 9}, 2) == 8);
    assert(run({1, 3, 7, 5, 10, 3}, 3) == 6);

    assert(run({5}, 1) == 0);
    assert(run({9, 5, 1}, 0) == 0); // Only goes down
    assert(run({1, 3}, 5) == 0); // The fee costs too much
    assert(run({1, 2, 1, 2}, 0) == 2);

    assert(run({1, 5, 4, 9}, 2) == 6); // Better to keep it than to pay the fee twice
    assert(run({1, 4, 6, 2, 8, 3, 10, 14}, 3) == 13);
    assert(run({2, 1, 4, 4, 2, 3, 2, 5, 1, 2}, 1) == 4);

    { // Biggest
        // 50,000 prices, the most LeetCode allows. 25,000 trades make 49,997 each
        std::vector<int> prices;
        for (int i = 0; i < 50000; ++i) prices.push_back(i % 2 == 0 ? 1 : 49999);
        assert(run(prices, 1) == 1249925000);
    }

    { // Biggest climbing
        // One trade, from the first day to the last
        std::vector<int> prices;
        for (int i = 0; i < 49999; ++i) prices.push_back(i + 1);
        assert(run(prices, 9) == 49989);
    }

    std::cout << "All tests passed!" << std::endl;
}
