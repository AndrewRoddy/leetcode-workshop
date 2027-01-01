#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(sameTree(test.convertBST(makeTree({4, 1, 6, 0, 2, 5, 7, null, null, null, 3, null, null, null, 8})), makeTree({30, 36, 21, 36, 35, 26, 15, null, null, null, 33, null, null, null, 8})));
    assert(sameTree(test.convertBST(makeTree({0, null, 1})), makeTree({1, null, 1})));

    assert(sameTree(test.convertBST(makeTree({})), makeTree({})));
    assert(sameTree(test.convertBST(makeTree({3, 2, 4, 1})), makeTree({7, 9, 4, 10})));
    assert(sameTree(test.convertBST(makeTree({-1, -3, 2})), makeTree({1, -2, 2}))); // Negative numbers

    assert(sameTree(test.convertBST(makeTree({2, 0, 3, null, 1})), makeTree({5, 6, 3, null, 6})));

    { // Long chain
        std::vector<std::optional<int>> values = {1};
        for (int i = 1; i < 1000; ++i) {
            values.push_back(null);
            values.push_back(i + 1);
        }
        std::vector<std::optional<int>> expected = {500500};
        for (int i = 1; i < 1000; ++i) {
            expected.push_back(null);
            expected.push_back((1001000 - i * (i + 1)) / 2);
        }
        assert(sameTree(test.convertBST(makeTree(values)), makeTree(expected)));
    }

    std::cout << "All tests passed!" << std::endl;
}
