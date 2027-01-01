#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert((listValues(test.sortList(makeList({4, 2, 1, 3}))) == std::vector<int>{1, 2, 3, 4}));
    assert((listValues(test.sortList(makeList({-1, 5, 3, 4, 0}))) == std::vector<int>{-1, 0, 3, 4, 5}));
    assert((listValues(test.sortList(makeList({}))) == std::vector<int>{}));

    assert((listValues(test.sortList(makeList({1}))) == std::vector<int>{1}));
    assert((listValues(test.sortList(makeList({2, 1}))) == std::vector<int>{1, 2}));
    assert((listValues(test.sortList(makeList({3, 1, 3, 1, 2}))) == std::vector<int>{1, 1, 2, 3, 3})); // Repeats
    assert((listValues(test.sortList(makeList({5, 4, 3, 2, 1}))) == std::vector<int>{1, 2, 3, 4, 5}));

    assert((listValues(test.sortList(makeList({0, -1, 0, -2}))) == std::vector<int>{-2, -1, 0, 0}));
    assert((listValues(test.sortList(makeList({1, 2, 3}))) == std::vector<int>{1, 2, 3})); // Already sorted

    { // Biggest
        // 50,000 nodes, the most LeetCode allows, in the opposite order
        // Comparing every pair takes over a billion steps
        std::vector<int> values;
        for (int i = 0; i < 50000; ++i) values.push_back(50000 - i);
        std::vector<int> expected;
        for (int i = 0; i < 50000; ++i) expected.push_back(i + 1);
        assert((listValues(test.sortList(makeList(values))) == expected));
    }

    { // Biggest repeats
        // Only five different numbers
        std::vector<int> values;
        for (int i = 0; i < 50000; ++i) values.push_back(i % 5);
        std::vector<int> expected;
        for (int i = 0; i < 50000; ++i) expected.push_back(i / 10000);
        assert((listValues(test.sortList(makeList(values))) == expected));
    }

    std::cout << "All tests passed!" << std::endl;
}
