#include <cassert>
#include <iostream>
#include <vector>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

std::vector<std::vector<int>> partValues(std::vector<ListNode*> parts) {
    std::vector<std::vector<int>> values;
    for (ListNode* part : parts) values.push_back(listValues(part));
    return values;
}

int main() {
    Solution test;

    assert((partValues(test.splitListToParts(makeList({1, 2, 3}), 5)) == std::vector<std::vector<int>>{{1}, {2}, {3}, {}, {}}));
    assert((partValues(test.splitListToParts(makeList({1, 2, 3, 4, 5, 6, 7, 8, 9, 10}), 3)) == std::vector<std::vector<int>>{{1, 2, 3, 4}, {5, 6, 7}, {8, 9, 10}}));

    assert((partValues(test.splitListToParts(makeList({}), 2)) == std::vector<std::vector<int>>{{}, {}}));
    assert((partValues(test.splitListToParts(makeList({1, 2, 3}), 1)) == std::vector<std::vector<int>>{{1, 2, 3}}));
    assert((partValues(test.splitListToParts(makeList({1, 2, 3, 4}), 2)) == std::vector<std::vector<int>>{{1, 2}, {3, 4}}));
    assert((partValues(test.splitListToParts(makeList({1, 2, 3, 4, 5}), 3)) == std::vector<std::vector<int>>{{1, 2}, {3, 4}, {5}}));

    std::cout << "All tests passed!" << std::endl;
}
