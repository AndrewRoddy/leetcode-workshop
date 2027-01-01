#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert((test.getAllElements(makeTree({2, 1, 4}), makeTree({1, 0, 3})) == std::vector<int>{0, 1, 1, 2, 3, 4}));
    assert((test.getAllElements(makeTree({1, null, 8}), makeTree({8, 1})) == std::vector<int>{1, 1, 8, 8}));

    assert((test.getAllElements(makeTree({}), makeTree({})) == std::vector<int>{}));
    assert((test.getAllElements(makeTree({}), makeTree({5, 1, 7})) == std::vector<int>{1, 5, 7}));
    assert((test.getAllElements(makeTree({0, -10, 10}), makeTree({})) == std::vector<int>{-10, 0, 10}));
    assert((test.getAllElements(makeTree({2, 1, 3}), makeTree({5, 4, 6})) == std::vector<int>{1, 2, 3, 4, 5, 6}));

    assert((test.getAllElements(makeTree({0}), makeTree({0})) == std::vector<int>{0, 0})); // The same number in both
    assert((test.getAllElements(makeTree({5, 1, 9}), makeTree({6, 2, 7})) == std::vector<int>{1, 2, 5, 6, 7, 9}));

    { // Long chains
        // 1000 nodes each. One has the even numbers, the other has the odd ones
        std::vector<std::optional<int>> values1 = {0};
        for (int i = 1; i < 1000; ++i) {
            values1.push_back(null);
            values1.push_back(i * 2);
        }
        std::vector<std::optional<int>> values2 = {1};
        for (int i = 1; i < 1000; ++i) {
            values2.push_back(null);
            values2.push_back(i * 2 + 1);
        }
        std::vector<int> expected;
        for (int i = 0; i < 2000; ++i) expected.push_back(i);
        assert((test.getAllElements(makeTree(values1), makeTree(values2)) == expected));
    }

    std::cout << "All tests passed!" << std::endl;
}
