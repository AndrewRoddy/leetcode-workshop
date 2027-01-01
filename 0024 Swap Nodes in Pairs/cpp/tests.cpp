#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert((listValues(test.swapPairs(makeList({1, 2, 3, 4}))) == std::vector<int>{2, 1, 4, 3}));
    assert((listValues(test.swapPairs(makeList({}))) == std::vector<int>{}));
    assert((listValues(test.swapPairs(makeList({1}))) == std::vector<int>{1}));
    assert((listValues(test.swapPairs(makeList({1, 2, 3}))) == std::vector<int>{2, 1, 3}));

    assert((listValues(test.swapPairs(makeList({1, 2}))) == std::vector<int>{2, 1}));
    assert((listValues(test.swapPairs(makeList({5, 5, 6, 7, 8, 9}))) == std::vector<int>{5, 5, 7, 6, 9, 8}));

    assert((listValues(test.swapPairs(makeList({1, 2, 3, 4, 5}))) == std::vector<int>{2, 1, 4, 3, 5}));

    { // Biggest
        // 100 nodes, the most LeetCode allows
        std::vector<int> values;
        for (int i = 0; i < 100; ++i) values.push_back(i);
        std::vector<int> expected;
        for (int i = 0; i < 100; ++i) expected.push_back(i % 2 == 0 ? i + 1 : i - 1);
        assert((listValues(test.swapPairs(makeList(values))) == expected));
    }

    std::cout << "All tests passed!" << std::endl;
}
