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

    std::cout << "All tests passed!" << std::endl;
}
