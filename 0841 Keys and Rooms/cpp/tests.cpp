#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// canVisitAllRooms needs variables to reference, so this lets us pass values directly
bool run(std::vector<std::vector<int>> rooms) {
    Solution test;
    return test.canVisitAllRooms(rooms);
}

int main() {
    assert(run({{1}, {2}, {3}, {}}) == true);
    assert(run({{1, 3}, {3, 0, 1}, {2}, {0}}) == false);

    assert(run({{}, {}}) == false);
    assert(run({{1}, {0}}) == true);
    assert(run({{3}, {}, {1}, {2}}) == true);
    assert(run({{1}, {0}, {3}, {2}}) == false); // 2 and 3 only open each other

    std::cout << "All tests passed!" << std::endl;
}
