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

    assert((test.largestValues(makeTree({-2147483647 - 1})) == std::vector<int>{-2147483647 - 1})); // The smallest number allowed
    assert((test.largestValues(makeTree({5, 4, 6, 9, null, null, 1})) == std::vector<int>{5, 6, 9}));
    assert((test.largestValues(makeTree({1, -9, -8, -7, -6})) == std::vector<int>{1, -8, -6}));

    { // Big
        // A full tree with 13 levels
        std::vector<std::optional<int>> values;
        for (int i = 0; i < 8191; ++i) values.push_back(i);
        assert((test.largestValues(makeTree(values)) == std::vector<int>{0, 2, 6, 14, 30, 62, 126, 254, 510, 1022, 2046, 4094, 8190}));
    }

    { // Long chain
        std::vector<std::optional<int>> values = {0};
        for (int i = 1; i < 1000; ++i) {
            values.push_back(null);
            values.push_back(0 - i);
        }
        std::vector<int> expected;
        for (int i = 0; i < 1000; ++i) expected.push_back(0 - i);
        assert((test.largestValues(makeTree(values)) == expected));
    }

    std::cout << "All tests passed!" << std::endl;
}
