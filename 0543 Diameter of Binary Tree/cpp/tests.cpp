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

    std::cout << "All tests passed!" << std::endl;
}
