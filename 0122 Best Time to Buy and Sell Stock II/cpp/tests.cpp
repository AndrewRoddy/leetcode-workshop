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

    std::cout << "All tests passed!" << std::endl;
}
