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

    std::cout << "All tests passed!" << std::endl;
}
