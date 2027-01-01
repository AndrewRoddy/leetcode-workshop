#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// twoCitySchedCost needs variables to reference, so this lets us pass values directly
int run(std::vector<std::vector<int>> costs) {
    Solution test;
    return test.twoCitySchedCost(costs);
}

int main() {
    assert(run({{10, 20}, {30, 200}, {400, 50}, {30, 20}}) == 110);
    assert(run({{259, 770}, {448, 54}, {926, 667}, {184, 139}, {840, 118}, {577, 469}}) == 1859);

    assert(run({{1, 100}, {2, 3}}) == 4); // Both prefer A, but one has to go to B
    assert(run({{5, 5}, {5, 5}}) == 10);
    assert(run({{515, 563}, {451, 713}, {537, 709}, {343, 819}, {855, 779}, {457, 60}, {650, 359}, {631, 42}}) == 3086);

    assert(run({{1, 2}, {1, 1000}}) == 3); // Cheapest for both is A, so give it to the one who saves more
    assert(run({{10, 1}, {10, 2}, {10, 3}, {10, 4}}) == 23);

    { // Biggest
        // 100 people, the most LeetCode allows. 2 * (1 + 2 + ... + 50)
        std::vector<std::vector<int>> costs;
        for (int i = 0; i < 100; ++i) costs.push_back({i + 1, 100 - i});
        assert(run(costs) == 2550);
    }

    std::cout << "All tests passed!" << std::endl;
}
