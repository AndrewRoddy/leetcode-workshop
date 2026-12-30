#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

// findCircleNum needs variables to reference, so this lets us pass values directly
int run(std::vector<std::vector<int>> isConnected) {
    Solution test;
    return test.findCircleNum(isConnected);
}

int main() {
    assert(run({{1, 1, 0}, {1, 1, 0}, {0, 0, 1}}) == 2);
    assert(run({{1, 0, 0}, {0, 1, 0}, {0, 0, 1}}) == 3);

    assert(run({{1}}) == 1);
    assert(run({{1, 0, 0, 1}, {0, 1, 1, 0}, {0, 1, 1, 1}, {1, 0, 1, 1}}) == 1); // 0 reaches 1 through 3 and 2
    assert(run({{1, 1}, {1, 1}}) == 1);

    std::cout << "All tests passed!" << std::endl;
}
