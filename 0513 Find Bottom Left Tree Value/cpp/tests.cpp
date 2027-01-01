#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.findBottomLeftValue(makeTree({2, 1, 3})) == 1);
    assert(test.findBottomLeftValue(makeTree({1, 2, 3, 4, null, 5, 6, null, null, 7})) == 7);

    assert(test.findBottomLeftValue(makeTree({-1})) == -1);
    assert(test.findBottomLeftValue(makeTree({1, null, 2})) == 2); // Only a right side
    assert(test.findBottomLeftValue(makeTree({1, 2, 3, null, 4, 5})) == 4);

    assert(test.findBottomLeftValue(makeTree({1, 2, 3, 4, null, null, 5, null, null, 6})) == 6); // The deepest is on the right side
    assert(test.findBottomLeftValue(makeTree({5, 4, 6, 3, null, null, 7})) == 3);
    assert(test.findBottomLeftValue(makeTree({0, null, -1})) == -1);

    { // Big
        // A full tree with 13 levels
        std::vector<std::optional<int>> values;
        for (int i = 0; i < 8191; ++i) values.push_back(i);
        assert(test.findBottomLeftValue(makeTree(values)) == 4095);
    }

    { // Long chain
        std::vector<std::optional<int>> values = {0};
        for (int i = 1; i < 1000; ++i) {
            values.push_back(null);
            values.push_back(i);
        }
        assert(test.findBottomLeftValue(makeTree(values)) == 999);
    }

    std::cout << "All tests passed!" << std::endl;
}
