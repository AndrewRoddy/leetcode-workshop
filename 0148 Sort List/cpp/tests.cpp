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

    std::cout << "All tests passed!" << std::endl;
}
