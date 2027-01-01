#include <cassert>
#include <iostream>
#define TESTING // Skips the main() in main.cpp
#include "main.cpp"

int main() {
    Solution test;

    assert(test.diameterOfBinaryTree(makeTree({1, 2, 3, 4, 5})) == 3);
    assert(test.diameterOfBinaryTree(makeTree({1, 2})) == 1);

    assert(test.diameterOfBinaryTree(makeTree({1})) == 0);
    assert(test.diameterOfBinaryTree(makeTree({1, null, 2, null, 3})) == 2);
    assert(test.diameterOfBinaryTree(makeTree({1, 2, null, 3, 4, 5, null, null, 6, 7, null, null, 8})) == 6); // The longest path misses the root

    assert(test.diameterOfBinaryTree(makeTree({1, 2, null, 3, 4, 5, null, null, 6})) == 4); // The longest path is under the 2

    { // Long chain
        std::vector<std::optional<int>> values = {0};
        for (int i = 1; i < 1000; ++i) {
            values.push_back(null);
            values.push_back(i % 100);
        }
        assert(test.diameterOfBinaryTree(makeTree(values)) == 999);
    }

    { // Full tree
        // 10 levels, so the longest path goes down 9 on each side
        std::vector<std::optional<int>> values;
        for (int i = 0; i < 1023; ++i) values.push_back(i % 100);
        assert(test.diameterOfBinaryTree(makeTree(values)) == 18);
    }

    std::cout << "All tests passed!" << std::endl;
}
