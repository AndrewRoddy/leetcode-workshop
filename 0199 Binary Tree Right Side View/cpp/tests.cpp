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

    assert((test.rightSideView(makeTree({1, 2, 3, null, 5, null, null, 6})) == std::vector<int>{1, 3, 5, 6})); // The left side goes deeper
    assert((test.rightSideView(makeTree({1, 2, null, null, 3})) == std::vector<int>{1, 2, 3}));

    { // Biggest
        // 100 nodes going down the left side, the most LeetCode allows
        std::vector<std::optional<int>> values = {0};
        for (int i = 1; i < 100; ++i) {
            values.push_back(i);
            values.push_back(null);
        }
        std::vector<int> expected;
        for (int i = 0; i < 100; ++i) expected.push_back(i);
        assert((test.rightSideView(makeTree(values)) == expected));
    }

    std::cout << "All tests passed!" << std::endl;
}
