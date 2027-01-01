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

    assert((partValues(test.splitListToParts(makeList({5, 5}), 2)) == std::vector<std::vector<int>>{{5}, {5}}));
    assert((partValues(test.splitListToParts(makeList({1, 2, 3, 4, 5, 6, 7}), 3)) == std::vector<std::vector<int>>{{1, 2, 3}, {4, 5}, {6, 7}}));
    assert((partValues(test.splitListToParts(makeList({0, 1, 2, 3, 4, 5, 6, 7}), 3)) == std::vector<std::vector<int>>{{0, 1, 2}, {3, 4, 5}, {6, 7}}));

    { // Biggest
        // 1000 nodes in 50 parts, the most LeetCode allows
        std::vector<int> values;
        for (int i = 0; i < 1000; ++i) values.push_back(i);
        std::vector<std::vector<int>> expected(50, std::vector<int>(20));
        for (int row = 0; row < 50; ++row) {
            for (int column = 0; column < 20; ++column) expected[row][column] = row * 20 + column;
        }
        assert((partValues(test.splitListToParts(makeList(values), 50)) == expected));
    }

    std::cout << "All tests passed!" << std::endl;
}
