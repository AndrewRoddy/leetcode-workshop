#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.sumNumbers(makeTree({1, 2, 3})) == 25);
    assert(test.sumNumbers(makeTree({4, 9, 0, 5, 1})) == 1026);

    assert(test.sumNumbers(makeTree({0})) == 0);
    assert(test.sumNumbers(makeTree({7})) == 7);
    assert(test.sumNumbers(makeTree({0, 1})) == 1); // Starts with a 0
    assert(test.sumNumbers(makeTree({1, 2, null, 3, null, 4})) == 1234);

    assert(test.sumNumbers(makeTree({1, 0})) == 10);
    assert(test.sumNumbers(makeTree({1, 0, 0})) == 20);
    assert(test.sumNumbers(makeTree({1, null, 5, 9})) == 159);
    assert(test.sumNumbers(makeTree({0, 0, 0})) == 0);

    { // Long chain
        std::vector<std::optional<int>> values = {1};
        for (int i = 1; i < 9; ++i) {
            values.push_back(null);
            values.push_back(i + 1);
        }
        assert(test.sumNumbers(makeTree(values)) == 123456789);
    }

    { // Full tree
        // 32 leaves, and each one makes 111111
        std::vector<std::optional<int>> values;
        for (int i = 0; i < 63; ++i) values.push_back(1);
        assert(test.sumNumbers(makeTree(values)) == 3555552);
    }

    std::cout << "All tests passed!" << std::endl;
}
