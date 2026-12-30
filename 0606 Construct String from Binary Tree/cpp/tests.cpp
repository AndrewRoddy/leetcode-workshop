#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.tree2str(makeTree({1, 2, 3, 4})) == "1(2(4))(3)");
    assert(test.tree2str(makeTree({1, 2, 3, null, 4})) == "1(2()(4))(3)");

    assert(test.tree2str(makeTree({5})) == "5");
    assert(test.tree2str(makeTree({-1, null, -2})) == "-1()(-2)");
    assert(test.tree2str(makeTree({1, 2})) == "1(2)");

    std::cout << "All tests passed!" << std::endl;
}
