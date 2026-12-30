#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert((test.rightSideView(makeTree({1, 2, 3, null, 5, null, 4})) == std::vector<int>{1, 3, 4}));
    assert((test.rightSideView(makeTree({1, 2, 3, 4, null, null, null, 5})) == std::vector<int>{1, 3, 4, 5}));
    assert((test.rightSideView(makeTree({1, null, 3})) == std::vector<int>{1, 3}));
    assert((test.rightSideView(makeTree({})) == std::vector<int>{}));

    assert((test.rightSideView(makeTree({1, 2})) == std::vector<int>{1, 2}));
    assert((test.rightSideView(makeTree({1, 2, 3, 4, 5})) == std::vector<int>{1, 3, 5}));

    std::cout << "All tests passed!" << std::endl;
}
