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

    std::cout << "All tests passed!" << std::endl;
}
