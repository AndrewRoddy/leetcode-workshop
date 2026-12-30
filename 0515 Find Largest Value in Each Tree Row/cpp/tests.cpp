#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert((test.largestValues(makeTree({1, 3, 2, 5, 3, null, 9})) == std::vector<int>{1, 3, 9}));
    assert((test.largestValues(makeTree({1, 2, 3})) == std::vector<int>{1, 3}));

    assert((test.largestValues(makeTree({})) == std::vector<int>{}));
    assert((test.largestValues(makeTree({-5})) == std::vector<int>{-5}));
    assert((test.largestValues(makeTree({0, -3, -1})) == std::vector<int>{0, -1})); // A row of negatives

    std::cout << "All tests passed!" << std::endl;
}
