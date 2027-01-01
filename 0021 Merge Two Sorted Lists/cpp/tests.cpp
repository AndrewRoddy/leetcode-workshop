#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert((listValues(test.mergeTwoLists(makeList({1, 2, 4}), makeList({1, 3, 4}))) == std::vector<int>{1, 1, 2, 3, 4, 4}));
    assert((listValues(test.mergeTwoLists(makeList({}), makeList({}))) == std::vector<int>{}));
    assert((listValues(test.mergeTwoLists(makeList({}), makeList({0}))) == std::vector<int>{0}));

    assert((listValues(test.mergeTwoLists(makeList({5}), makeList({}))) == std::vector<int>{5}));
    assert((listValues(test.mergeTwoLists(makeList({1, 2, 3}), makeList({4, 5, 6}))) == std::vector<int>{1, 2, 3, 4, 5, 6}));
    assert((listValues(test.mergeTwoLists(makeList({4, 5}), makeList({-3, 1}))) == std::vector<int>{-3, 1, 4, 5}));
    assert((listValues(test.mergeTwoLists(makeList({2, 2}), makeList({2}))) == std::vector<int>{2, 2, 2}));

    assert((listValues(test.mergeTwoLists(makeList({-5}), makeList({1, 2, 4}))) == std::vector<int>{-5, 1, 2, 4}));
    assert((listValues(test.mergeTwoLists(makeList({1, 1, 5}), makeList({2, 3}))) == std::vector<int>{1, 1, 2, 3, 5}));

    { // Biggest
        // 50 nodes each, the most LeetCode allows. They take turns
        std::vector<int> values1;
        for (int i = 0; i < 50; ++i) values1.push_back(i * 2 - 50);
        std::vector<int> values2;
        for (int i = 0; i < 50; ++i) values2.push_back(i * 2 - 49);
        std::vector<int> expected;
        for (int i = 0; i < 100; ++i) expected.push_back(i - 50);
        assert((listValues(test.mergeTwoLists(makeList(values1), makeList(values2))) == expected));
    }

    std::cout << "All tests passed!" << std::endl;
}
