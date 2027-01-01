#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.findTarget(makeTree({5, 3, 6, 2, 4, null, 7}), 9) == true);
    assert(test.findTarget(makeTree({5, 3, 6, 2, 4, null, 7}), 28) == false);

    assert(test.findTarget(makeTree({1}), 2) == false); // Can't use the 1 twice
    assert(test.findTarget(makeTree({2, 1, 3}), 4) == true);
    assert(test.findTarget(makeTree({2, 1, 3}), 6) == false);
    assert(test.findTarget(makeTree({0, -2, 3}), 1) == true);

    assert(test.findTarget(makeTree({5, 3, 8, 2, 4}), 6) == true); // Both are on the left side
    assert(test.findTarget(makeTree({5, 3, 8, 2, 4}), 16) == false); // Can't use the 8 twice
    assert(test.findTarget(makeTree({0, -3, 4, -5, -1}), -6) == true);

    { // Long chain
        // 998 + 999 works, but there is only one 999
        std::vector<std::optional<int>> values = {0};
        for (int i = 1; i < 1000; ++i) {
            values.push_back(null);
            values.push_back(i);
        }
        assert(test.findTarget(makeTree(values), 1997) == true);
    }

    { // Long chain no match
        std::vector<std::optional<int>> values = {0};
        for (int i = 1; i < 1000; ++i) {
            values.push_back(null);
            values.push_back(i);
        }
        assert(test.findTarget(makeTree(values), 1998) == false);
    }

    std::cout << "All tests passed!" << std::endl;
}
