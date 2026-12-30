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

    std::cout << "All tests passed!" << std::endl;
}
