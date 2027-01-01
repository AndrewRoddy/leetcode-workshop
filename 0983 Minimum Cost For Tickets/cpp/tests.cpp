#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// mincostTickets needs variables to reference, so this lets us pass values directly
int run(std::vector<int> days, std::vector<int> costs) {
    Solution test;
    return test.mincostTickets(days, costs);
}

int main() {
    assert(run({1, 4, 6, 7, 8, 20}, {2, 7, 15}) == 11);
    assert(run({1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 30, 31}, {2, 7, 15}) == 17);

    assert(run({5}, {2, 7, 15}) == 2);
    assert(run({5}, {9, 3, 7}) == 3); // The 7-day pass is cheaper than the 1-day
    assert(run({1, 365}, {2, 7, 15}) == 4);

    assert(run({1, 7}, {5, 5, 99}) == 5); // 7 days covers the 1st to the 7th
    assert(run({1, 8}, {5, 5, 99}) == 10); // But not the 8th
    assert(run({1, 30}, {9, 9, 9}) == 9);
    assert(run({1, 31}, {9, 9, 9}) == 18);
    assert(run({1, 2, 3}, {5, 20, 4}) == 4); // The 30-day pass is the cheapest

    { // Biggest
        // Every day of the year. Twelve 30-day passes and one 7-day pass
        // Too slow without saving earlier answers
        std::vector<int> days;
        for (int i = 0; i < 365; ++i) days.push_back(i + 1);
        assert(run(days, {2, 7, 15}) == 187);
    }

    std::cout << "All tests passed!" << std::endl;
}
